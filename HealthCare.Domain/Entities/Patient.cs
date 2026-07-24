using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Domain.Entities
{
    public class Patient:BaseEntity
    {
        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
        public string Address { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public int Age { get; set; }
        public ICollection<Patient> Patients { get; set; }
    }
}
