using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HealthCare.Domain.Entities
{
    public class Doctor:BaseEntity
    {
        public Guid UserId {  get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
        public string ContactNumber { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public decimal ConsultationFee { get; set; }

        public ICollection<Appointment> Appointments { get; set; }

    }
}
