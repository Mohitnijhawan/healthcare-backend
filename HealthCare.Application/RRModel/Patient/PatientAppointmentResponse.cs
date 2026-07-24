using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.RRModel.Patient
{
    public class PatientAppointmentResponse
    {
        public Guid AppointmentId { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public decimal ConsultationFee { get; set; }

        public string ContactNumber { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public AppointmentStatus Status { get; set; }

        public string? Symptoms { get; set; }

    }
}

