using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.Auth;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("sign-up")]
        public async Task<Result<SignUpResponse>> SignUp(SignUpRequest model)
        {
            return await authService.SignUp(model);
        }

        [HttpPost("login")]
        public async Task<Result<LoginResponse>> Login(LoginRequest model)
        {
            return await authService.Login(model);
        }


        [HttpGet("get-dashboard-data")]
        public async Task<Result<AdminDashboardResponse>> GetDashboard()
        {
            return await authService.GetDashboard();
        }


        [HttpPost("forgot-password")]
        public async Task<Result<string>> ForgotPassword(ForgotPasswordRequest model)
        {
            return await authService.ForgotPassword(model);
        }


        [HttpPost("reset-password")]
        public async Task<Result<string>> ResetPassword(ResetPasswordRequest model)
        {
            return await authService.ResetPassword(model);
        }

        [HttpPost("google-login")]
        public async Task<Result<LoginResponse>> GoogleLoginAsync(GoogleLoginRequest model)
        {
            return await authService.GoogleLoginAsync(model);
        }

    }
}
