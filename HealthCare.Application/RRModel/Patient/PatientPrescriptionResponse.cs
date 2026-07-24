using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.Patient
{
    public class PatientPrescriptionResponse
    {
        public Guid Id { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public string Diagnosis { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }
    }
}
