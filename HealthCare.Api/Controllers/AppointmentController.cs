using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.Appointment;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController(IAppointmentService appointmentService) : ControllerBase
    {
        [Authorize]
        [HttpPost("book-appointment")]
        public async Task<Result<AppointmentResponse>> BookAppointment(AppointmentRequest model)
        {
            return await appointmentService.BookAppointment(model);
        }

        [Authorize]
        [HttpGet("get-appointments")]
        public async Task<Result<IEnumerable<PatientAppointmentResponse>>> GetMyAppointments()
        {
            return await appointmentService.GetMyAppointments();
        }
    }
}
