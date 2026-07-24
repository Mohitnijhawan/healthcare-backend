using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.RRModel.Prescription;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;

namespace HealthCare.Persistance.Repository
{
    public class PrescriptionRepository(HealthCareDbContext context) : BaseRepository<Prescription>(context), IPrescriptionRepository
    {
                    public async Task<PatientPrescriptionFullDetailResponse> GetDoctorPrescriptionByAppointment(
                  Guid appointmentId,
                  Guid doctorId)
                    {
                        var query = @"
                    SELECT
                        PR.Id,
                        U.FullName AS DoctorName,
                        A.AppointmentDate,
                        PR.Diagnosis,
                        PR.Notes,
                        PR.CreatedAt
                    FROM Prescriptions PR
                    INNER JOIN Appointments A
                        ON PR.AppointmentId = A.Id
                    INNER JOIN Doctors D
                        ON A.DoctorId = D.Id
                    INNER JOIN Users U
                        ON D.UserId = U.Id
                    WHERE A.Id = @appointmentId
                    AND A.DoctorId = @doctorId";

                        return (await FirstOrDefaultAsync<PatientPrescriptionFullDetailResponse>(
                            query,
                            new
                            {
                                appointmentId,
                                doctorId
                            }))!;
        }

        public async Task<PatientPrescriptionFullDetailResponse> GetPatientPrescriptionById(Guid prescriptionId, Guid patientId)
        {
                                        var query = $@"SELECT
                                PR.Id,
                                U.FullName AS DoctorName,
                                A.AppointmentDate,
                                PR.Diagnosis,
                                PR.Notes,
                                PR.CreatedAt
                            FROM Prescriptions PR
                            INNER JOIN Appointments A
                                ON PR.AppointmentId = A.Id
                            INNER JOIN Doctors D
                                ON A.DoctorId = D.Id
                            INNER JOIN Users U
                                ON D.UserId = U.Id
                            WHERE PR.Id = @id
                            AND A.PatientId = @patientId";
            return (await FirstOrDefaultAsync
       <PatientPrescriptionFullDetailResponse>(
           query,
           new
           {
               id = prescriptionId,
               patientId
           }))!;
        }

        public async Task<IEnumerable<PatientPrescriptionResponse>>
    GetPatientPrescriptions(Guid patientId)
        {
            var query = @"
        SELECT
            PR.Id,
            U.FullName AS DoctorName,
            A.AppointmentDate,
            PR.Diagnosis,
            PR.CreatedAt
        FROM Prescriptions PR
        INNER JOIN Appointments A
            ON PR.AppointmentId = A.Id
        INNER JOIN Doctors D
            ON A.DoctorId = D.Id
        INNER JOIN Users U
            ON D.UserId = U.Id
        WHERE A.PatientId = @patientId
        ORDER BY PR.CreatedAt DESC";

            return await QueryAsync<PatientPrescriptionResponse>(
                query,
                new { patientId });
        }

        public  async Task<PatientPrescriptionFullDetailResponse?> GetPrescriptionForDoctor(Guid prescriptionId, Guid doctorId)
        {
            var query = @"
                    SELECT
                        PR.Id,
                        U.FullName AS DoctorName,
                        A.AppointmentDate,
                        PR.Diagnosis,
                        PR.Notes,
                        PR.CreatedAt
                    FROM Prescriptions PR
                    INNER JOIN Appointments A ON PR.AppointmentId = A.Id
                    INNER JOIN Doctors D ON A.DoctorId = D.Id
                    INNER JOIN Users U ON D.UserId = U.Id
                    WHERE PR.Id = @prescriptionId
                    AND A.DoctorId = @doctorId";

            return await FirstOrDefaultAsync<PatientPrescriptionFullDetailResponse>(
                query,
                new { prescriptionId, doctorId });
        }

        public  async Task<PatientPrescriptionFullDetailResponse> GetPrescriptionForPdf(Guid prescriptionId, Guid patientId)
        {
                        var query = @"
                    SELECT
                        PR.Id,
                        U.FullName AS DoctorName,
                        A.AppointmentDate,
                        PR.Diagnosis,
                        PR.Notes,
                        PR.CreatedAt
                    FROM Prescriptions PR
                    INNER JOIN Appointments A ON PR.AppointmentId = A.Id
                    INNER JOIN Doctors D ON A.DoctorId = D.Id
                    INNER JOIN Users U ON D.UserId = U.Id
                    WHERE PR.Id = @prescriptionId
                    AND A.PatientId = @patientId";

            return await FirstOrDefaultAsync<PatientPrescriptionFullDetailResponse>(
                query,
                new { prescriptionId, patientId });
        }

        public async Task<IEnumerable<PrescriptionResponse>> GetPrescriptions()
        {
            var query = $@"Select * from Prescriptions";
            return await QueryAsync<PrescriptionResponse>(query);
        }
    }
}
