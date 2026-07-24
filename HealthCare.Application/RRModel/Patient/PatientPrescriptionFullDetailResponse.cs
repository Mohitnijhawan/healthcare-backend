using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.PrescriptionItem;

namespace HealthCare.Application.RRModel.Patient
{
    public class PatientPrescriptionFullDetailResponse
    {
        public Guid Id { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public string Diagnosis { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public List<PrescriptionItemResponse> Medicines { get; set; }
            = new();
    }
}
