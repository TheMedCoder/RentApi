using Microsoft.AspNetCore.Mvc;
using RentARideApplication.DTOs.Auth;
using RentARideApplication.Services;
using RentARideApi.Common.Models;

namespace RentARideApi.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            if (!result.IsSuccess)
            {
                return BadRequest(new ApiResponse<object>(false, result.ErrorMessage!));
            }
            return Ok(new ApiResponse<AuthResponse>(true, "Registered successfully", result.Data));
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (!result.IsSuccess)
            {
                if (result.StatusCode == 401)
                    return Unauthorized(new ApiResponse<object>(false, result.ErrorMessage!));
                
                return BadRequest(new ApiResponse<object>(false, result.ErrorMessage!));
            }
            return Ok(new ApiResponse<AuthResponse>(true, "Login successful", result.Data));
        }
    }
}
