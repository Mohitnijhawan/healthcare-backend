using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Google.Apis.Auth;
using HealthCare.Application.Abstraction.AppEncryption;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.IEmailService;
using HealthCare.Application.Abstraction.IJWTProvider;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.Abstraction.TemplateRenderer;
using HealthCare.Application.Common.StaticContent;
using HealthCare.Application.RRModel.Auth;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;
using HealthCare.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace HealthCare.Application.Services
{
    public class AuthService(IAuthRepository authRepository,IMapper mapper,IUnitOfWork unitOfWork,IAppEncryption appencryption,IJWTProvider jWTProvider,IDoctorRepository doctorRepository,IPatientRepository patientRepository,IPrescriptionRepository prescriptionRepository,IAppointmentRepository appointmentRepository,IEmailService emailService,IEmailTemplateRenderer emailTemplateRenderer,ICacheService cacheService,IConfiguration configuration) : IAuthService
    {
        private const string AuthCacheKey = "auth";
        public async Task<Result<string>> ForgotPassword(ForgotPasswordRequest model)
        {
            var user = await authRepository.FirstOrDefaultAsync(x => x.Email == model.Email);

            if (user is null)
            {
                return Result<string>.Failure("No such Email Exists");
            }

            if (!user.IsActive)
            {
                return Result<string>.Failure("Your account is blocked, please contact admin");
            }

            var randomOtp = new Random().Next(1000, 9999);

            user.ConfirmationCode = randomOtp;

            await authRepository.UpdateAsync(user);

            var returnVal = await unitOfWork.SaveChangesAsync();

            if (returnVal > 0)
            {
                var renderTemplate = await emailTemplateRenderer
                    .GetEmailTemplateAsync(EmailTemplateNames.ForgotPassword);

                var emailTemplate = renderTemplate
                    .Replace(ForgotPasswordContent.Name, user.FullName)
                    .Replace(ForgotPasswordContent.Otp, randomOtp.ToString());

                await emailService.SendEmailAsync(new EmailRequest
                {
                    To = user.Email,
                    Subject = ForgotPasswordContent.Subject,
                    Body = emailTemplate
                });

                return Result<string>.Success("OTP sent successfully.",200);
            }

            return Result<string>.Failure("Unable to send OTP. Please try again.");
        }

        public async Task<Result<AdminDashboardResponse>> GetDashboard()
        {
            var cacheResponse = await cacheService.GetAsync<AdminDashboardResponse>(AuthCacheKey);
            if(cacheResponse is null)
            {
                return Result<AdminDashboardResponse>.Success(cacheResponse, "Dashboard Data fetched", 200);
            }
            var patients = await patientRepository.GetPatients();
            var doctors = await doctorRepository.GetAllDoctors();
            var appointments = await appointmentRepository.GetAppointments();
            var prescriptions = await prescriptionRepository.GetPrescriptions();

            var response = new AdminDashboardResponse
            {
                TotalDoctors = doctors.Count(),
                TotalPatients = patients.Count(),
                TotalAppointments = appointments.Count(),
                PendingAppointments = appointments.Count(x => x.Status == AppointmentStatus.Pending),
                ApprovedAppointments = appointments.Count(x => x.Status == AppointmentStatus.Approved),
                TotalPrescriptions = prescriptions.Count()
            };
            await cacheService.SetAsync(AuthCacheKey, response,TimeSpan.FromMinutes(30));

            return Result<AdminDashboardResponse>.Success(
                response,
                "Dashboard fetched successfully",
                200);
        }

        public async Task<Result<LoginResponse>> GoogleLoginAsync(GoogleLoginRequest model)
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(
                model.IdToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[]
                    {
                configuration["Google:ClientId"]
                    }
                });


            var email = payload.Email;
            var fullName = payload.Name;
            var googleId = payload.Subject;


            var user = await authRepository
                .FirstOrDefaultAsync(x => x.Email == email);


            if (user is null)
            {
                var password = Guid.NewGuid().ToString();

                var salt = appencryption.GenerateSalt();

                var passwordHash = appencryption.HashPassword(password, salt);


                user = new User
                {
                    Email = email,
                    FullName = fullName,
                    GoogleId = googleId,
                    PasswordHash = passwordHash,
                    Salt = salt,
                    UserRole = UserRole.Patient,
                    IsActive = true
                };


                await authRepository.AddAsync(user);
                await unitOfWork.SaveChangesAsync();
            }


            if (user.IsActive != true)
            {
                return Result<LoginResponse>.Failure(
                    "Your Account Is Blocked, Contact Admin",
                    StatusCodes.Status400BadRequest);
            }


            var loginResponse = new LoginResponse
            {
                UserId = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                UserRole = user.UserRole,
                Token = jWTProvider.GenerateAuthToken(user)
            };


            return Result<LoginResponse>
                .Success(loginResponse, "Google Login Successfully");
        }
        #region authentication
        public async Task<Result<LoginResponse>> Login(LoginRequest model)
        {
            var user = await authRepository.FirstOrDefaultAsync(user => user.Email == model.Email);
            if (user is null)
            {
                return Result<LoginResponse>.Failure("Username or Password is incorrect", StatusCodes.Status400BadRequest);
            }
            var hashPassword = appencryption.HashPassword(model.Password, user.Salt);
            if (!hashPassword.Equals(user.PasswordHash))
            {
                return Result<LoginResponse>.Failure("Username or Password is incorrect", StatusCodes.Status400BadRequest);
            }
            if (user.IsActive != true)
            {
                return Result<LoginResponse>.Failure("Your Account Is Blocked, Contact Admin", StatusCodes.Status400BadRequest);
            }
            var loginResponse = new LoginResponse()
            {
                UserId = user.Id,
                Email = user.Email,
                Token = jWTProvider.GenerateAuthToken(user),
                UserRole = user.UserRole,
                FullName=user.FullName
               

            };
            return Result<LoginResponse>.Success(loginResponse, "Logged in successfully");
        }

        public async Task<Result<string>> ResetPassword(ResetPasswordRequest model)
        {
            var user = await authRepository.FirstOrDefaultAsync(x => x.Email == model.Email);

            if (user is null)
            {
                return Result<string>.Failure("Email does not exist.");
            }

            if (user.ConfirmationCode is null)
            {
                return Result<string>.Failure("No OTP found. Please request a new OTP.");
            }

            if (user.ConfirmationCode != model.Otp)
            {
                return Result<string>.Failure("Invalid OTP.");
            }

            var salt = appencryption.GenerateSalt();

            var hashPassword = appencryption.HashPassword(model.NewPassword, salt);

            user.Salt = salt;
            user.PasswordHash = hashPassword;
            user.ConfirmationCode = null;

            await authRepository.UpdateAsync(user);

            var result = await unitOfWork.SaveChangesAsync();

            if (result > 0)
            {
                return Result<string>.Success("Your password has been changed successfully.");
            }

            return Result<string>.Failure("Failed to reset password. Please try again later.");
        }

        public async Task<Result<SignUpResponse>> SignUp(SignUpRequest model)
        {
            var isExists = await authRepository.FirstOrDefaultAsync(x => x.Email == model.Email);

            if (isExists is not null)
            {
                return Result<SignUpResponse>.Failure("Email Already Exists Can't able to SignUp", 400);
            }

            var user = mapper.Map<User>(model);

            user.Salt = appencryption.GenerateSalt();
            user.PasswordHash = appencryption.HashPassword(model.Password, user.Salt);
            user.UserRole = Domain.Enums.UserRole.Patient;
            user.FullName = model.FullName;

            await authRepository.AddAsync(user);

            var returnValue = await unitOfWork.SaveChangesAsync();

            if (returnValue > 0)
            {
                var renderTemplate = await emailTemplateRenderer
                    .GetEmailTemplateAsync(EmailTemplateNames.Welcome);

                var emailTemplate = renderTemplate
                    .Replace(WelcomeEmailContent.Name, user.FullName)
                    .Replace(WelcomeEmailContent.LoginUrl, "http://localhost:5173/api/auth/login");

                await emailService.SendEmailAsync(new EmailRequest
                {
                    To = user.Email,
                    Subject = WelcomeEmailContent.Subject,
                    Body = emailTemplate
                });

                var response = mapper.Map<SignUpResponse>(user);

                return Result<SignUpResponse>.Success(
                    response,
                    "SignUp Successfully",
                    201);
            }

            return Result<SignUpResponse>.Failure(
                "There is an error please try again later",
                400);
        }
        #endregion
    }
}
