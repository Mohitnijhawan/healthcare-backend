using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Domain.Entities
{
    public class User:BaseEntity
    {
        public string Email { get; set; } = string.Empty;

        public string FullName { get; set; }=string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public string Salt { get; set; }= string.Empty;

        public UserRole UserRole { get; set; }

        public bool IsActive { get; set; } = true;

        public int? ConfirmationCode {  get; set; }


        public string? GoogleId { get; set; }

        public ICollection<Doctor> Doctors { get; set; }
        public ICollection<Patient> Patients { get; set; }


    }
}
