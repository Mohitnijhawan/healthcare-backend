using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.RRModel.Appointment;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;

namespace HealthCare.Persistance.Repository
{
    public class AppointmentRepository(HealthCareDbContext context) : BaseRepository<Appointment>(context), IAppointmentRepository
    {
        public async Task<IEnumerable<AppointmentResponse>> GetAppointments()
        {
            var query = $@"Select * from Appointments";
            return await QueryAsync<AppointmentResponse>(query);

         }

        public async Task<IEnumerable<PatientAppointmentResponse>> GetPatientAppointments(Guid id)
        {

            var query = $@"Select
                            A.Id AS AppointmentId,
                            U.FullName AS DoctorName,
                            D.Specialization,
                            D.ConsultationFee,
                            D.ContactNumber,
                            A.AppointmentDate,
                            A.Status,
                            A.Symptoms
                        FROM Appointments A
                        INNER JOIN Doctors D
                            ON A.DoctorId = D.Id
                        INNER JOIN Users U
                            ON D.UserId = U.Id
                        WHERE A.PatientId = @id
                        ORDER BY A.AppointmentDate DESC";

            return await QueryAsync<PatientAppointmentResponse>(query, new { id });
        }
    }
}
