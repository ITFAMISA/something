using Microsoft.Extensions.Logging;
using AttendanceSystem.Models;
using AttendanceSystem.Models.DTOs;
using AttendanceSystem.Models.Enums;
using AttendanceSystem.Repositories.Interfaces;
using AttendanceSystem.Services.Interfaces;

namespace AttendanceSystem.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRepository<Schedule> _scheduleRepository;
        private readonly TicketPrinterService _printerService;
        private readonly ILogger<AttendanceService>? _logger;

        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            IEmployeeRepository employeeRepository,
            IRepository<Schedule> scheduleRepository,
            TicketPrinterService printerService,
            ILogger<AttendanceService>? logger = null)
        {
            _attendanceRepository = attendanceRepository;
            _employeeRepository = employeeRepository;
            _scheduleRepository = scheduleRepository;
            _printerService = printerService;
            _logger = logger;
        }

        public async Task<AttendanceRecord> ProcessAttendanceAsync(AttendanceEventArgs eventArgs)
        {
            try
            {
                // 1. Buscar empleado
                var employee = await _employeeRepository.GetByEmployeeIdAsync(eventArgs.UserId);
                if (employee == null)
                {
                    _logger?.LogWarning($"Empleado no encontrado: {eventArgs.UserId}");
                    throw new Exception($"Empleado {eventArgs.UserId} no encontrado en la base de datos");
                }

                // 2. Calcular estado de asistencia
                var status = await CalculateAttendanceStatusAsync(employee.Id, eventArgs.CheckTime, eventArgs.CheckType);

                // 3. Crear registro de asistencia
                var record = new AttendanceRecord
                {
                    EmployeeId = employee.Id,
                    DeviceId = eventArgs.DeviceId > 0 ? eventArgs.DeviceId : null,
                    CheckTime = eventArgs.CheckTime,
                    CheckType = eventArgs.CheckType,
                    VerifyMode = eventArgs.VerifyMode,
                    WorkCode = eventArgs.WorkCode,
                    Status = status,
                    TicketPrinted = false,
                    CreatedAt = DateTime.Now
                };

                // 4. Guardar en base de datos
                await _attendanceRepository.AddAsync(record);

                // 5. Imprimir ticket minimalista
                try
                {
                    bool printSuccess = await _printerService.PrintMinimalTicketAsync(
                        employee.EmployeeId,
                        eventArgs.CheckTime,
                        eventArgs.CheckType
                    );

                    if (printSuccess)
                    {
                        record.TicketPrinted = true;
                        record.TicketPrintTime = DateTime.Now;
                        await _attendanceRepository.UpdateAsync(record);
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogError($"Error al imprimir ticket: {ex.Message}");
                    // No fallar si la impresión falla
                }

                _logger?.LogInformation($"Asistencia procesada: {employee.FullName} - {eventArgs.CheckTime}");

                return record;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error al procesar asistencia: {ex.Message}");
                throw;
            }
        }

        public async Task<AttendanceStatus> CalculateAttendanceStatusAsync(int employeeId, DateTime checkTime, CheckType checkType)
        {
            try
            {
                // Obtener el horario del empleado para el día de la semana
                var schedules = await _scheduleRepository.FindAsync(s =>
                    s.EmployeeId == employeeId &&
                    s.DayOfWeek == checkTime.DayOfWeek &&
                    s.IsActive);

                var schedule = schedules.FirstOrDefault();

                if (schedule == null)
                {
                    // Sin horario definido, considerarlo a tiempo
                    return AttendanceStatus.OnTime;
                }

                var checkTimeOnly = checkTime.TimeOfDay;

                if (checkType == CheckType.In)
                {
                    // Calcular si llegó tarde
                    var lateThreshold = schedule.CheckInTime.Add(TimeSpan.FromMinutes(schedule.GracePeriodMinutes));

                    if (checkTimeOnly <= schedule.CheckInTime)
                        return AttendanceStatus.OnTime;
                    else if (checkTimeOnly <= lateThreshold)
                        return AttendanceStatus.OnTime; // Dentro del período de gracia
                    else
                        return AttendanceStatus.Late;
                }
                else if (checkType == CheckType.Out)
                {
                    // Verificar si salió temprano
                    if (checkTimeOnly < schedule.CheckOutTime)
                        return AttendanceStatus.Early;
                    else if (checkTimeOnly > schedule.CheckOutTime.Add(TimeSpan.FromHours(1)))
                        return AttendanceStatus.Overtime;
                    else
                        return AttendanceStatus.OnTime;
                }

                return AttendanceStatus.OnTime;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error al calcular estado: {ex.Message}");
                return AttendanceStatus.OnTime; // Default
            }
        }

        public async Task<IEnumerable<AttendanceRecord>> GetTodayRecordsAsync()
        {
            return await _attendanceRepository.GetTodayRecordsAsync();
        }

        public async Task<IEnumerable<AttendanceRecord>> GetRecentRecordsAsync(int count = 50)
        {
            return await _attendanceRepository.GetRecentRecordsAsync(count);
        }

        public async Task<IEnumerable<AttendanceRecord>> GetRecordsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _attendanceRepository.GetByDateRangeAsync(startDate, endDate);
        }

        public async Task<bool> ReprintTicketAsync(int attendanceRecordId)
        {
            try
            {
                var record = await _attendanceRepository.GetByIdAsync(attendanceRecordId);
                if (record == null) return false;

                var employee = await _employeeRepository.GetByIdAsync(record.EmployeeId);
                if (employee == null) return false;

                return await _printerService.PrintMinimalTicketAsync(
                    employee.EmployeeId,
                    record.CheckTime,
                    record.CheckType
                );
            }
            catch
            {
                return false;
            }
        }
    }
}
