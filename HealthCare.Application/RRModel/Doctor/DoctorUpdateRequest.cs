using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.Doctor
{
    public class DoctorUpdateRequest
    {
        public string ContactNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
        public decimal ConsultationFee { get; set; }
    }
}
