using zkemkeeper;
using AttendanceSystem.Models.DTOs;
using AttendanceSystem.Models.Enums;

namespace AttendanceSystem.Utils
{
    public class ZKTecoDevice
    {
        private CZKEMClass? _device;
        private int _machineNumber = 1;
        private bool _isConnected = false;
        private string _ipAddress = string.Empty;
        private int _port = 4370;

        public event EventHandler<AttendanceEventArgs>? OnAttendanceReceived;
        public event EventHandler<string>? OnConnectionStatusChanged;

        public bool IsConnected => _isConnected;
        public string IpAddress => _ipAddress;
        public int Port => _port;

        public ZKTecoDevice()
        {
            _device = new CZKEMClass();
        }

        /// <summary>
        /// Conecta con el dispositivo ZKTeco
        /// </summary>
        public bool Connect(string ipAddress, int port = 4370, int timeout = 5000)
        {
            try
            {
                _ipAddress = ipAddress;
                _port = port;

                if (_device == null)
                {
                    _device = new CZKEMClass();
                }

                // Intentar conexión
                _isConnected = _device.Connect_Net(ipAddress, port);

                if (_isConnected)
                {
                    // Registrar eventos
                    RegisterEvents();

                    OnConnectionStatusChanged?.Invoke(this, $"Conectado a {ipAddress}:{port}");
                    return true;
                }
                else
                {
                    int errorCode = 0;
                    _device.GetLastError(ref errorCode);
                    OnConnectionStatusChanged?.Invoke(this, $"Error de conexión: Código {errorCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                OnConnectionStatusChanged?.Invoke(this, $"Excepción al conectar: {ex.Message}");
                _isConnected = false;
                return false;
            }
        }

        /// <summary>
        /// Desconecta del dispositivo
        /// </summary>
        public void Disconnect()
        {
            try
            {
                if (_device != null && _isConnected)
                {
                    UnregisterEvents();
                    _device.Disconnect();
                    _isConnected = false;
                    OnConnectionStatusChanged?.Invoke(this, "Desconectado");
                }
            }
            catch (Exception ex)
            {
                OnConnectionStatusChanged?.Invoke(this, $"Error al desconectar: {ex.Message}");
            }
        }

        /// <summary>
        /// Habilita o deshabilita el dispositivo
        /// </summary>
        public bool EnableDevice(bool enable)
        {
            if (_device == null || !_isConnected) return false;

            try
            {
                return _device.EnableDevice(_machineNumber, enable);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene el último código de error
        /// </summary>
        public int GetLastError()
        {
            if (_device == null) return -1;

            int errorCode = 0;
            _device.GetLastError(ref errorCode);
            return errorCode;
        }

        /// <summary>
        /// Registra los eventos del dispositivo
        /// </summary>
        private void RegisterEvents()
        {
            if (_device == null) return;

            // Evento principal de asistencia en tiempo real
            _device.OnAttTransactionEx += Device_OnAttTransactionEx;
            _device.OnFinger += Device_OnFinger;

            // Habilitar eventos en tiempo real
            _device.RegEvent(_machineNumber, 65535);
        }

        /// <summary>
        /// Desregistra los eventos del dispositivo
        /// </summary>
        private void UnregisterEvents()
        {
            if (_device == null) return;

            _device.OnAttTransactionEx -= Device_OnAttTransactionEx;
            _device.OnFinger -= Device_OnFinger;
        }

        /// <summary>
        /// Evento que se dispara cuando se registra una asistencia
        /// </summary>
        private void Device_OnAttTransactionEx(string enrollNumber, int isInValid, int attState,
            int verifyMethod, int year, int month, int day, int hour, int minute, int second, int workCode)
        {
            try
            {
                var checkTime = new DateTime(year, month, day, hour, minute, second);

                var eventArgs = new AttendanceEventArgs
                {
                    UserId = enrollNumber,
                    CheckTime = checkTime,
                    VerifyMode = (VerifyMode)verifyMethod,
                    CheckType = (CheckType)attState,
                    WorkCode = workCode,
                    DeviceId = _machineNumber
                };

                // Disparar evento
                OnAttendanceReceived?.Invoke(this, eventArgs);
            }
            catch (Exception ex)
            {
                OnConnectionStatusChanged?.Invoke(this, $"Error en evento de asistencia: {ex.Message}");
            }
        }

        /// <summary>
        /// Evento cuando se coloca un dedo
        /// </summary>
        private void Device_OnFinger()
        {
            // Evento opcional para feedback visual/sonoro
        }

        /// <summary>
        /// Obtiene todos los registros de asistencia del dispositivo
        /// </summary>
        public List<AttendanceEventArgs> GetAllAttendanceLogs()
        {
            var logs = new List<AttendanceEventArgs>();

            if (_device == null || !_isConnected) return logs;

            try
            {
                EnableDevice(false); // Deshabilitar durante lectura

                if (_device.ReadGeneralLogData(_machineNumber))
                {
                    string enrollNumber = string.Empty;
                    int verifyMode = 0;
                    int inOutMode = 0;
                    int year = 0, month = 0, day = 0, hour = 0, minute = 0, second = 0;
                    int workCode = 0;

                    while (_device.SSR_GetGeneralLogData(_machineNumber, out enrollNumber, out verifyMode,
                        out inOutMode, out year, out month, out day, out hour, out minute, out second, ref workCode))
                    {
                        var checkTime = new DateTime(year, month, day, hour, minute, second);

                        logs.Add(new AttendanceEventArgs
                        {
                            UserId = enrollNumber,
                            CheckTime = checkTime,
                            VerifyMode = (VerifyMode)verifyMode,
                            CheckType = (CheckType)inOutMode,
                            WorkCode = workCode,
                            DeviceId = _machineNumber
                        });
                    }
                }

                EnableDevice(true); // Re-habilitar
            }
            catch (Exception ex)
            {
                OnConnectionStatusChanged?.Invoke(this, $"Error al leer registros: {ex.Message}");
            }

            return logs;
        }

        /// <summary>
        /// Limpia los registros de asistencia del dispositivo
        /// </summary>
        public bool ClearAttendanceLogs()
        {
            if (_device == null || !_isConnected) return false;

            try
            {
                EnableDevice(false);
                bool result = _device.ClearGLog(_machineNumber);
                EnableDevice(true);
                return result;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene información de todos los usuarios registrados
        /// </summary>
        public Dictionary<string, string> GetAllUserInfo()
        {
            var users = new Dictionary<string, string>();

            if (_device == null || !_isConnected) return users;

            try
            {
                EnableDevice(false);

                if (_device.ReadAllUserID(_machineNumber))
                {
                    string enrollNumber = string.Empty;
                    string name = string.Empty;
                    string password = string.Empty;
                    int privilege = 0;
                    bool enabled = false;

                    while (_device.SSR_GetAllUserInfo(_machineNumber, out enrollNumber, out name,
                        out password, out privilege, out enabled))
                    {
                        if (!string.IsNullOrEmpty(enrollNumber))
                        {
                            users[enrollNumber] = name;
                        }
                    }
                }

                EnableDevice(true);
            }
            catch (Exception ex)
            {
                OnConnectionStatusChanged?.Invoke(this, $"Error al leer usuarios: {ex.Message}");
            }

            return users;
        }

        /// <summary>
        /// Registra un nuevo usuario en el dispositivo
        /// </summary>
        public bool SetUserInfo(string enrollNumber, string name, string password = "", int privilege = 0)
        {
            if (_device == null || !_isConnected) return false;

            try
            {
                EnableDevice(false);
                bool result = _device.SSR_SetUserInfo(_machineNumber, enrollNumber, name, password, privilege, true);
                EnableDevice(true);
                return result;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Elimina un usuario del dispositivo
        /// </summary>
        public bool DeleteUser(string enrollNumber)
        {
            if (_device == null || !_isConnected) return false;

            try
            {
                EnableDevice(false);
                bool result = _device.SSR_DeleteEnrollData(_machineNumber, enrollNumber, _machineNumber);
                EnableDevice(true);
                return result;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene información del dispositivo
        /// </summary>
        public Dictionary<string, string> GetDeviceInfo()
        {
            var info = new Dictionary<string, string>();

            if (_device == null || !_isConnected) return info;

            try
            {
                string firmwareVersion = string.Empty;
                _device.GetFirmwareVersion(_machineNumber, ref firmwareVersion);
                info["FirmwareVersion"] = firmwareVersion;

                string serialNumber = string.Empty;
                _device.GetSerialNumber(_machineNumber, out serialNumber);
                info["SerialNumber"] = serialNumber;

                string deviceName = string.Empty;
                _device.GetDeviceName(_machineNumber, out deviceName);
                info["DeviceName"] = deviceName;

                string platform = string.Empty;
                _device.GetPlatform(_machineNumber, ref platform);
                info["Platform"] = platform;
            }
            catch
            {
                // Ignorar errores
            }

            return info;
        }
    }
}
