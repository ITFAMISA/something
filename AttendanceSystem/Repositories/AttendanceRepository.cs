using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using AttendanceSystem.Repositories.Interfaces;

namespace AttendanceSystem.Repositories
{
    public class AttendanceRepository : Repository<AttendanceRecord>, IAttendanceRepository
    {
        public AttendanceRepository(AttendanceDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AttendanceRecord>> GetByEmployeeIdAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _dbSet
                .Include(a => a.Employee)
                .Include(a => a.Device)
                .Where(a => a.EmployeeId == employeeId);

            if (startDate.HasValue)
                query = query.Where(a => a.CheckTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.CheckTime <= endDate.Value);

            return await query.OrderByDescending(a => a.CheckTime).ToListAsync();
        }

        public async Task<IEnumerable<AttendanceRecord>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Include(a => a.Device)
                .Where(a => a.CheckTime >= startDate && a.CheckTime <= endDate)
                .OrderByDescending(a => a.CheckTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<AttendanceRecord>> GetTodayRecordsAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            return await _dbSet
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Include(a => a.Device)
                .Where(a => a.CheckTime >= today && a.CheckTime < tomorrow)
                .OrderByDescending(a => a.CheckTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<AttendanceRecord>> GetRecentRecordsAsync(int count = 50)
        {
            return await _dbSet
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Include(a => a.Device)
                .OrderByDescending(a => a.CheckTime)
                .Take(count)
                .ToListAsync();
        }

        public async Task<AttendanceRecord?> GetLastCheckAsync(int employeeId)
        {
            return await _dbSet
                .Where(a => a.EmployeeId == employeeId)
                .OrderByDescending(a => a.CheckTime)
                .FirstOrDefaultAsync();
        }
    }
}
