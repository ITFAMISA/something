using AttendanceSystem.Models;

namespace AttendanceSystem.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<bool> ValidateCredentialsAsync(string username, string password);
    }
}
