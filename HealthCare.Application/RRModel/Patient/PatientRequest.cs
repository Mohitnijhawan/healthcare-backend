using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace HealthCare.Application.RRModel.Patient
{
    public class PatientRequest
    {
        public string Address { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public int Age { get; set; }
        public IFormFile? file {  get; set; }
    }
}
