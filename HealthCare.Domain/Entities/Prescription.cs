using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HealthCare.Domain.Entities
{
    public class Prescription:BaseEntity
    {
        public Guid AppointmentId { get; set; }

        [ForeignKey(nameof(AppointmentId))]
        public Appointment Appointment { get; set; }

        public string Diagnosis { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public ICollection<PrescriptionItem> PrescriptionItems { get; set; }
            = new List<PrescriptionItem>();
    }
}
