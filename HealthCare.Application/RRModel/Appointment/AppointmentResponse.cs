using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.RRModel.Appointment
{
   
        public class AppointmentResponse
        {
            public Guid Id { get; set; }

            public Guid PatientId { get; set; }

            public Guid DoctorId { get; set; }

            public DateTime AppointmentDate { get; set; }

            public AppointmentStatus Status { get; set; }

            public string? Symptoms { get; set; }
        }
    
}
