using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Appointment;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IAppointmentRepository:IBaseRepository<Appointment>
    {
        Task<IEnumerable<PatientAppointmentResponse>> GetPatientAppointments(Guid id);

        Task<IEnumerable<AppointmentResponse>> GetAppointments();

    }
}
