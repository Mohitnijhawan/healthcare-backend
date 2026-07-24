using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Domain.Entities
{
    public class Appointment : BaseEntity
    {
        public Guid PatientId { get; set; }

        [ForeignKey(nameof(PatientId))]
        public Patient Patient { get; set; }

        public Guid DoctorId { get; set; }
        [ForeignKey(nameof(DoctorId))]
        public Doctor Doctor { get; set; }

        public DateTime AppointmentDate { get; set; }

        public AppointmentStatus Status { get; set; }

        public string? Symptoms { get; set; }

        public Prescription? Prescription { get; set; }

        public ICollection<ChatMessage> ChatMessages { get; set; }
    = new List<ChatMessage>();

    }
}
