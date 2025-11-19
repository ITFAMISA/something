using AttendanceSystem.Models;
using AttendanceSystem.Models.DTOs;
using AttendanceSystem.Models.Enums;

namespace AttendanceSystem.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<AttendanceRecord> ProcessAttendanceAsync(AttendanceEventArgs eventArgs);
        Task<IEnumerable<AttendanceRecord>> GetTodayRecordsAsync();
        Task<IEnumerable<AttendanceRecord>> GetRecentRecordsAsync(int count = 50);
        Task<IEnumerable<AttendanceRecord>> GetRecordsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<AttendanceStatus> CalculateAttendanceStatusAsync(int employeeId, DateTime checkTime, CheckType checkType);
        Task<bool> ReprintTicketAsync(int attendanceRecordId);
    }
}
