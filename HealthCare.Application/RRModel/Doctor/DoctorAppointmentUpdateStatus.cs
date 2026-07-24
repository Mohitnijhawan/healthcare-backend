using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.RRModel.Doctor
{
    public class DoctorAppointmentUpdateStatus
    {
        public Guid AppointmentId { get; set; }

        public AppointmentStatus Status { get; set; }
    }
}
