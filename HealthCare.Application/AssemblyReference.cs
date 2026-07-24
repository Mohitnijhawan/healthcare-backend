using HealthCare.Application.Abstraction.IEmailService;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.MapperProfile;
using HealthCare.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HealthCare.Application
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { }, typeof(AssemblyMarker));
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IAppFileService, AppFileService>();
            services.AddScoped<IPrescriptionService, PrescriptionService>();
            services.AddScoped<IPrescriptionItemService, PrescriptionItemService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IChatMessageService, ChatMessageService>();
            services.AddScoped<IChatHistoryService, ChatHistoryService>();
            services.AddScoped<IAIService, AIService>();
            services.AddScoped<IGroqService, GroqService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IAboutService, AboutService>();
            services.AddScoped<IContactInfoService, ContactInfoService>();
            services.AddScoped<IServicesProvideService, ServicesProvideService>();
            return services;
        }
    }
}
