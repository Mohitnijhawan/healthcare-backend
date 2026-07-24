using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.Doctor
{
    public class DoctorCardResponse
    {
        public Guid DoctorId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? FilePath { get; set; }

        public string Specialization { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public decimal ConsultationFee { get; set; }
    }
}
