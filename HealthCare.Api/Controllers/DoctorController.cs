    using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.Doctor;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController(IDoctorService doctorService) : ControllerBase
    {
        [Authorize]
        [HttpPost("create-doctor")]
        public async Task<Result<DoctorResponse>> AddDoctor([FromForm] DoctorRequest model)
        {
            return await doctorService.AddDoctor(model);
        }

        [Authorize]
        [HttpGet("doctor-profile")]
        public async Task<Result<DoctorResponse>> GetMyDoctorProfile()
        {
            return await doctorService.GetMyDoctorProfile();
        }

        [Authorize]
        [HttpGet("appointments")]
        public async Task<Result<IEnumerable<DoctorAppointmentResponse>>> GetDoctorAppointments()
        {
            return await doctorService.GetDoctorAppointments();
        }

        [Authorize]
        [HttpPut("update-status")]
        public async Task<Result<string>> UpdateAppointment(DoctorAppointmentUpdateStatus model)
        {
            return await doctorService.UpdateAppointment(model);
        }   

        [Authorize]
        [HttpPut("update-doctor-profile")]
        public async Task<Result<DoctorResponse>> UpdateDoctorProfile(DoctorUpdateRequest model)
        {
            return await doctorService.UpdateDoctorProfile(model);
        }


        [Authorize]
        [HttpGet("get-all-doctors")]
        public async Task<Result<IEnumerable<DoctorCardResponse>>> GetAllDoctors()
        {
            return await doctorService.GetAllDoctors();
        }


        [Authorize]
        [HttpGet("prescription-for-doctor/{id:guid}")]
        public async Task<Result<PatientPrescriptionFullDetailResponse>> GetPrescriptionByAppointment(Guid id)
        {
            return await doctorService.GetPrescriptionByAppointment(id);
        }


        [Authorize]
        [HttpGet("doctor-by-specialization/{specialization:alpha}")]
        public async Task<Result<IEnumerable<DoctorCardResponse>>> GetDoctorsBySpecialization(string specialization)
        {
            return await doctorService.GetDoctorsBySpecialization(specialization);
        }


        [Authorize]
        [HttpGet("get-doctor-specializations")]
        public async Task<Result<IEnumerable<string>>> GetpecializationOfDoctors()
        {
            return await doctorService.GetpecializationOfDoctors();
        }


        [Authorize]
        [HttpGet("get-doctor-by-name/{name:alpha}")]
        public async Task<Result<IEnumerable<DoctorCardResponse>>> GetDoctorsByName(string name)
        {
            return await doctorService.GetDoctorsByName(name);
        }

        [HttpGet("get-doctors-for-pagination/{pageNo:int}/{pageSize:int}")]
        public async Task<Result<IEnumerable<DoctorCardResponse>>> GetAllDoctorsForPagination(int pageNo, int pageSize)
        {
            return await doctorService.GetAllDoctorsForPagination(pageNo, pageSize);
        }
    }
}
