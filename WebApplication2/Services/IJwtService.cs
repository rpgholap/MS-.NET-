using WebApplication2.Models;

namespace WebApplication2.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
