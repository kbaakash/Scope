using Scope.DTOs.Auth;

namespace Scope.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> Login(LoginRequestDto dto);
    }
}
