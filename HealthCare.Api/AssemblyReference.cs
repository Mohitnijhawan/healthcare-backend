using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HealthCare.Api.HubService;
using HealthCare.Application;
using HealthCare.Application.Abstraction.IEmailService;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Domain.Entities;
using HealthCare.InfraStructure;
using HealthCare.InfraStructure.RazorPay;
using HealthCare.Persistance;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Infrastructure;

namespace HealthCare.Api
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddApiService(this IServiceCollection services,IConfiguration configuration,IWebHostEnvironment environment)
        {
            services.AddControllers();
            services.AddSignalR();
            services.AddOpenApi();
            services.AddHttpContextAccessor();
            services.Configure<OpenAISettings>(
    configuration.GetSection("OpenAI"));
            services.Configure<EmailSettings>(
    configuration.GetSection("EmailSettings"));

            services.Configure<RazorPaySettings>(
    configuration.GetSection("Razorpay"));
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = "localhost:6379";
                options.InstanceName = "HealthCare_";
            });

            services.AddHttpClient();
            services.AddCors(options =>
            {
                options.AddPolicy("ReactPolicy", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:5173")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IChatService, ChatService>();
            services.AddApplicationService().AddPersistanceService(configuration).AddInfraStructureService(environment.IsDevelopment(),environment.WebRootPath);
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme=JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.MapInboundClaims = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidAudience = configuration["JWT:Audience"],
                    ValidateAudience = true,
                    ValidIssuer = configuration["JWT:Issuer"],
                    ValidateIssuer = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime=true,
                    RequireExpirationTime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]!)),
                    NameClaimType = ClaimTypes.NameIdentifier
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) &&--
                            path.StartsWithSegments("/notificationHub") || path.StartsWithSegments("/chatHub") ) 
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine("FAILED: " + context.Exception.Message);
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        Console.WriteLine("VALIDATED");
                        return Task.CompletedTask; 
                    }
                };
            });
            services.AddAuthorization();
            return services;
        }
    }
}
