using RentARideApplication.Common.Models;
using RentARideApplication.DTOs.Auth;

namespace RentARideApplication.Services
{
    public interface IAuthService
    {
        Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request);
        Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request);
    }
}
