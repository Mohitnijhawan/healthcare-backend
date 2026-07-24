using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.RRModel.Prescription;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IPrescriptionRepository:IBaseRepository<Prescription>
    {
        Task<IEnumerable<PatientPrescriptionResponse>> GetPatientPrescriptions(Guid patientId);

        Task<PatientPrescriptionFullDetailResponse> GetDoctorPrescriptionByAppointment(
    Guid appointmentId,
    Guid doctorId);


        Task<PatientPrescriptionFullDetailResponse?> GetPrescriptionForPdf(Guid prescriptionId, Guid patientId);
        Task<PatientPrescriptionFullDetailResponse?> GetPrescriptionForDoctor(Guid prescriptionId, Guid doctorId);

        Task<PatientPrescriptionFullDetailResponse>
   GetPatientPrescriptionById(
       Guid prescriptionId,
       Guid patientId);


        Task<IEnumerable<PrescriptionResponse>> GetPrescriptions();
    }
}
