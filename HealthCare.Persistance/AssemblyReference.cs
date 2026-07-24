using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.Services;
using HealthCare.Persistance.Data;
using HealthCare.Persistance.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HealthCare.Persistance
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddPersistanceService(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<HealthCareDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString(nameof(HealthCareDbContext)));
            });
            services.AddScoped<IUnitOfWork,UnitOfWork>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IDoctorRepository, DoctorRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IAppFileRepository, AppFileRepository>();
            services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();
            services.AddScoped<IPrescriptionItemRepository, PrescriptionItemRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IChatClearHistoryRepository, ChatHistoryRepository>();
            services.AddScoped<IAboutRepository, AboutRepository>();
            services.AddScoped<IContactInfoRepository, ContactInfoRepository>();
            services.AddScoped<IServicesProvideRepository, ServicesProvideRepository>();
            return services;

        }

    }
}
