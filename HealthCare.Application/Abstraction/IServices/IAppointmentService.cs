using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Appointment;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IAppointmentService
    {
        Task<Result<AppointmentResponse>> BookAppointment(AppointmentRequest model);

        Task<Result<IEnumerable<PatientAppointmentResponse>>> GetMyAppointments();
    }
}
