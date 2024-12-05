
using Aims.Application.DTO.Auth;

namespace Aims.Application.Services.Auth
{
    public interface IAuthenticationService
    {
        Task<string> Login(LoginRequest request);
        Task<string> Register(RegisterRequest request);
    }
}
