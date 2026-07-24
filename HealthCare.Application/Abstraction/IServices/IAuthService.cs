using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Auth;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IAuthService
    {
        Task<Result<SignUpResponse>> SignUp(SignUpRequest model);
        Task<Result<LoginResponse>> Login(LoginRequest model);
        Task<Result<AdminDashboardResponse>> GetDashboard();
        Task<Result<string>> ForgotPassword(ForgotPasswordRequest model);
        Task<Result<string>> ResetPassword(ResetPasswordRequest model);

        Task<Result<LoginResponse>> GoogleLoginAsync(GoogleLoginRequest model);

    }
}
