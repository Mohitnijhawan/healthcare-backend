using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace HealthCare.Application.RRModel.Doctor
{
    public class DoctorRequest
    {
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public decimal ConsultationFee { get; set; }

        public IFormFile? file { get; set; }

    }
}
