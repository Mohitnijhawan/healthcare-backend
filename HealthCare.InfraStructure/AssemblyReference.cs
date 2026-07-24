using HealthCare.Application.Abstraction.AppEncryption;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.Identity;
using HealthCare.Application.Abstraction.IEmailService;
using HealthCare.Application.Abstraction.IJWTProvider;
using HealthCare.Application.Abstraction.IStorageServices;
using HealthCare.Application.Abstraction.TemplateRenderer;
using HealthCare.Infrastructure.Services;
using HealthCare.InfraStructure.Identity;
using HealthCare.InfraStructure.TemplateRenderer;
using Microsoft.Extensions.DependencyInjection;

namespace HealthCare.InfraStructure
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddInfraStructureService(this  IServiceCollection services,bool isDevelopment,string WebRootPath)
        {
            if (isDevelopment)
            {
                services.AddSingleton<IStorageService>(new StorageServices.LocalStorageService.StorageService(WebRootPath));
            }
            services.AddScoped<IJWTProvider, JWTProvider.JWTProvider>();
            services.AddScoped<IAppEncryption, AppEncryption.AppEncryption>();
            services.AddScoped<IHttpContextService, HttpContextService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();
            services.AddScoped<ICacheService, Cache.CacheService>();
            return services;
        }
    }
}
