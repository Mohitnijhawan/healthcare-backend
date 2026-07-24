using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.RRModel.Patient
{
    public class PatientUpdateRequest
    {
        public string Address { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
       
    }
}
