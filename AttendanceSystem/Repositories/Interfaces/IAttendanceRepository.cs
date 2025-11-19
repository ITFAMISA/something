using AttendanceSystem.Models;

namespace AttendanceSystem.Repositories.Interfaces
{
    public interface IAttendanceRepository : IRepository<AttendanceRecord>
    {
        Task<IEnumerable<AttendanceRecord>> GetByEmployeeIdAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null);
        Task<IEnumerable<AttendanceRecord>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<AttendanceRecord>> GetTodayRecordsAsync();
        Task<IEnumerable<AttendanceRecord>> GetRecentRecordsAsync(int count = 50);
        Task<AttendanceRecord?> GetLastCheckAsync(int employeeId);
    }
}
