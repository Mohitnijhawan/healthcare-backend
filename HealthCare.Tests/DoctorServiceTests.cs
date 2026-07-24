using AutoMapper;
using HealthCare.Application.Abstraction.AppEncryption;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.Identity;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IStorageServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.Services;
using Moq;

namespace HealthCare.Tests
{
    public class DoctorServiceTests
    {
        private readonly Mock<IDoctorRepository> _doctorRepository;
        private readonly Mock<IMapper> _mapper;
        private readonly Mock<IAuthRepository> _authRepository;
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<IAppEncryption> _appEncryption;
        private readonly Mock<IHttpContextService> _httpContextService;
        private readonly Mock<IAppointmentRepository> _appointmentRepository;
        private readonly Mock<INotificationService> _notificationService;
        private readonly Mock<IStorageService> _storageService;
        private readonly Mock<IAppFileRepository> _appFileRepository;
        private readonly Mock<IPatientRepository> _patientRepository;
        private readonly Mock<IPrescriptionRepository> _prescriptionRepository;
        private readonly Mock<IPrescriptionItemRepository> _prescriptionItemRepository;
        private readonly Mock<ICacheService> _cacheService;

        private readonly DoctorService _doctorService;


        public DoctorServiceTests()
        {
            _doctorRepository = new Mock<IDoctorRepository>();
            _mapper = new Mock<IMapper>();
            _authRepository = new Mock<IAuthRepository>();
            _unitOfWork = new Mock<IUnitOfWork>();
            _appEncryption = new Mock<IAppEncryption>();
            _httpContextService = new Mock<IHttpContextService>();
            _appointmentRepository = new Mock<IAppointmentRepository>();
            _notificationService = new Mock<INotificationService>();
            _storageService = new Mock<IStorageService>();
            _appFileRepository = new Mock<IAppFileRepository>();
            _patientRepository = new Mock<IPatientRepository>();
            _prescriptionRepository = new Mock<IPrescriptionRepository>();
            _prescriptionItemRepository = new Mock<IPrescriptionItemRepository>();
            _cacheService = new Mock<ICacheService>();

            _doctorService = new DoctorService(
                _doctorRepository.Object,
                _mapper.Object,
                _authRepository.Object,
                _unitOfWork.Object,
                _appEncryption.Object,
                _httpContextService.Object,
                _appointmentRepository.Object,
                _notificationService.Object,
                _storageService.Object,
                _appFileRepository.Object,
                _patientRepository.Object,
                _prescriptionRepository.Object,
                _prescriptionItemRepository.Object,
                _cacheService.Object
            );
        }

        [Fact]
        public async Task GetSpecializationOfDoctors_ShouldReturnSuccess_WhenSpecializationsExist()
        {
            // Arrange
            var specializations = new List<string>
{
    "Cardiologist",
    "Dentist",
    "Neurologist"
};

            _doctorRepository
    .Setup(x => x.GetSpecializations())
    .ReturnsAsync(specializations);


            // Act
            var result = await _doctorService.GetpecializationOfDoctors();


            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(3, result.Data.Count());
            Assert.Equal("Specializations Fetched Successfully", result.Message);

        }


    }
}
