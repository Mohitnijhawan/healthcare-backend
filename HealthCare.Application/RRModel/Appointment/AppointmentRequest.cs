using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.Appointment
{
    public class AppointmentRequest
    {
        public Guid DoctorId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string? Symptoms { get; set; }
    }
}
