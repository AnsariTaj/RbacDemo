using RbacDemo.Models;

namespace RbacDemo.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
