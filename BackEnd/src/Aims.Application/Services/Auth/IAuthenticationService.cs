
using Aims.Application.DTO.Auth;

namespace Aims.Application.Services.Auth
{
    public interface IAuthenticationService
    {
        Task<LoginResponse> Login(LoginRequest request);
        Task<RegisterResponse> Register(RegisterRequest request);
        Task VerifyEmail(string token);
    }
}
