using Microsoft.Extensions.Logging;
using AttendanceSystem.Models;
using AttendanceSystem.Models.DTOs;
using AttendanceSystem.Repositories.Interfaces;
using AttendanceSystem.Services.Interfaces;
using AttendanceSystem.Utils;

namespace AttendanceSystem.Services.Background
{
    public class RealtimeListenerService
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IRepository<Device> _deviceRepository;
        private readonly ILogger<RealtimeListenerService>? _logger;

        private Dictionary<int, ZKTecoDevice> _connectedDevices = new Dictionary<int, ZKTecoDevice>();
        private CancellationTokenSource? _cancellationTokenSource;
        private Task? _monitoringTask;
        private bool _isRunning = false;

        public event EventHandler<AttendanceRecord>? OnNewAttendanceRecord;
        public event EventHandler<string>? OnStatusChanged;

        public bool IsRunning => _isRunning;

        public RealtimeListenerService(
            IAttendanceService attendanceService,
            IRepository<Device> deviceRepository,
            ILogger<RealtimeListenerService>? logger = null)
        {
            _attendanceService = attendanceService;
            _deviceRepository = deviceRepository;
            _logger = logger;
        }

        /// <summary>
        /// Inicia el servicio de escucha en tiempo real
        /// </summary>
        public async Task StartAsync()
        {
            if (_isRunning)
            {
                _logger?.LogWarning("El servicio ya está en ejecución");
                return;
            }

            try
            {
                _cancellationTokenSource = new CancellationTokenSource();
                _isRunning = true;

                OnStatusChanged?.Invoke(this, "Iniciando servicio de monitoreo...");

                // Obtener todos los dispositivos activos
                var devices = await _deviceRepository.FindAsync(d => d.IsActive);

                // Conectar a cada dispositivo
                foreach (var device in devices)
                {
                    await ConnectToDeviceAsync(device);
                }

                // Iniciar tarea de monitoreo para reconexión automática
                _monitoringTask = Task.Run(() => MonitorConnectionsAsync(_cancellationTokenSource.Token));

                OnStatusChanged?.Invoke(this, "Servicio de monitoreo iniciado");
                _logger?.LogInformation("Servicio de escucha en tiempo real iniciado");
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error al iniciar servicio: {ex.Message}");
                _isRunning = false;
                throw;
            }
        }

        /// <summary>
        /// Detiene el servicio de escucha
        /// </summary>
        public async Task StopAsync()
        {
            if (!_isRunning)
                return;

            try
            {
                OnStatusChanged?.Invoke(this, "Deteniendo servicio de monitoreo...");

                // Cancelar monitoreo
                _cancellationTokenSource?.Cancel();

                // Desconectar todos los dispositivos
                foreach (var kvp in _connectedDevices)
                {
                    kvp.Value.Disconnect();
                }

                _connectedDevices.Clear();

                // Esperar a que termine la tarea de monitoreo
                if (_monitoringTask != null)
                {
                    await _monitoringTask;
                }

                _isRunning = false;

                OnStatusChanged?.Invoke(this, "Servicio de monitoreo detenido");
                _logger?.LogInformation("Servicio de escucha detenido");
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error al detener servicio: {ex.Message}");
            }
        }

        /// <summary>
        /// Conecta a un dispositivo específico
        /// </summary>
        private async Task ConnectToDeviceAsync(Device device)
        {
            try
            {
                var zkDevice = new ZKTecoDevice();

                // Suscribirse a eventos
                zkDevice.OnAttendanceReceived += async (sender, eventArgs) =>
                {
                    await OnDeviceAttendanceReceivedAsync(device, eventArgs);
                };

                zkDevice.OnConnectionStatusChanged += (sender, message) =>
                {
                    _logger?.LogInformation($"[Dispositivo {device.Name}] {message}");
                    OnStatusChanged?.Invoke(this, $"[{device.Name}] {message}");
                };

                // Intentar conexión
                bool connected = zkDevice.Connect(device.IpAddress, device.Port);

                if (connected)
                {
                    _connectedDevices[device.Id] = zkDevice;
                    OnStatusChanged?.Invoke(this, $"Conectado a {device.Name} ({device.IpAddress})");
                    _logger?.LogInformation($"Conectado al dispositivo {device.Name}");

                    // Actualizar última sincronización
                    device.LastSync = DateTime.Now;
                    await _deviceRepository.UpdateAsync(device);
                }
                else
                {
                    OnStatusChanged?.Invoke(this, $"Fallo al conectar con {device.Name}");
                    _logger?.LogWarning($"No se pudo conectar al dispositivo {device.Name}");
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error al conectar con dispositivo {device.Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Maneja evento de asistencia recibida del dispositivo
        /// </summary>
        private async Task OnDeviceAttendanceReceivedAsync(Device device, AttendanceEventArgs eventArgs)
        {
            try
            {
                _logger?.LogInformation($"Asistencia recibida: {eventArgs.UserId} - {eventArgs.CheckTime}");

                // Procesar asistencia (guardar en BD e imprimir ticket)
                eventArgs.DeviceId = device.Id;
                var record = await _attendanceService.ProcessAttendanceAsync(eventArgs);

                // Notificar a la UI
                OnNewAttendanceRecord?.Invoke(this, record);

                _logger?.LogInformation($"Asistencia procesada exitosamente para {eventArgs.UserId}");
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error al procesar asistencia: {ex.Message}");
                OnStatusChanged?.Invoke(this, $"Error al procesar asistencia: {ex.Message}");
            }
        }

        /// <summary>
        /// Monitorea las conexiones y reconecta si es necesario
        /// </summary>
        private async Task MonitorConnectionsAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(5), cancellationToken);

                    // Verificar conexiones
                    var devices = await _deviceRepository.FindAsync(d => d.IsActive);

                    foreach (var device in devices)
                    {
                        if (!_connectedDevices.ContainsKey(device.Id) ||
                            !_connectedDevices[device.Id].IsConnected)
                        {
                            _logger?.LogInformation($"Intentando reconectar con {device.Name}...");
                            OnStatusChanged?.Invoke(this, $"Reconectando con {device.Name}...");

                            // Desconectar si existe
                            if (_connectedDevices.ContainsKey(device.Id))
                            {
                                _connectedDevices[device.Id].Disconnect();
                                _connectedDevices.Remove(device.Id);
                            }

                            // Reconectar
                            await ConnectToDeviceAsync(device);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger?.LogError($"Error en monitoreo: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Agrega un nuevo dispositivo al monitoreo
        /// </summary>
        public async Task AddDeviceAsync(Device device)
        {
            if (_isRunning && device.IsActive)
            {
                await ConnectToDeviceAsync(device);
            }
        }

        /// <summary>
        /// Remueve un dispositivo del monitoreo
        /// </summary>
        public void RemoveDevice(int deviceId)
        {
            if (_connectedDevices.ContainsKey(deviceId))
            {
                _connectedDevices[deviceId].Disconnect();
                _connectedDevices.Remove(deviceId);
                OnStatusChanged?.Invoke(this, $"Dispositivo {deviceId} removido del monitoreo");
            }
        }

        /// <summary>
        /// Obtiene el estado de las conexiones
        /// </summary>
        public Dictionary<int, bool> GetConnectionStatuses()
        {
            var statuses = new Dictionary<int, bool>();

            foreach (var kvp in _connectedDevices)
            {
                statuses[kvp.Key] = kvp.Value.IsConnected;
            }

            return statuses;
        }

        /// <summary>
        /// Sincroniza registros desde un dispositivo
        /// </summary>
        public async Task<int> SyncDeviceLogsAsync(int deviceId)
        {
            if (!_connectedDevices.ContainsKey(deviceId))
            {
                throw new Exception("Dispositivo no conectado");
            }

            var zkDevice = _connectedDevices[deviceId];
            var logs = zkDevice.GetAllAttendanceLogs();

            int processedCount = 0;

            foreach (var log in logs)
            {
                try
                {
                    log.DeviceId = deviceId;
                    await _attendanceService.ProcessAttendanceAsync(log);
                    processedCount++;
                }
                catch (Exception ex)
                {
                    _logger?.LogError($"Error al procesar log: {ex.Message}");
                }
            }

            _logger?.LogInformation($"Sincronizados {processedCount} registros del dispositivo {deviceId}");
            return processedCount;
        }
    }
}
