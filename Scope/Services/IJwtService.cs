using Scope.Models;

namespace Scope.Services
{
    public interface IJwtService
    {
        string GenerateJwtToken(User user);
    }
}
