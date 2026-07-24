using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.RRModel.Patient
{
    public class PatientResponse
    {
        public Guid Id {  get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public int Age { get; set; }
        public string? FilePath { get; set; } = string.Empty;
    }
}
