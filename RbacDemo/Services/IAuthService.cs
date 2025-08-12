using RbacDemo.Models;

namespace RbacDemo.Services
{
    public interface IAuthService
    {
        Task<User?> ValidateCredentialsAsync(string username, string password);
        Task<User> RegisterAsync(string username, string password, string role);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetByIdAsync(int id);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> UpdateUserRoleAsync(int id, string newRole);
    }
}
