using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.RRModel.Doctor
{
    public class DoctorAppointmentResponse
    {
        public Guid AppointmentId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public string? Symptoms { get; set; }
        public string? PatientImage { get; set; }

        public Gender Gender { get; set; }

        public int Age { get; set; }

        public AppointmentStatus Status { get; set; }

    }
}
