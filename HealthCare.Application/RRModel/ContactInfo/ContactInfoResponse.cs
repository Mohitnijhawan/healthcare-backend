using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HealthCare.Application.RRModel.ContactInfo
{
    public class ContactInfoResponse
    {
        public Guid Id {  get; set; }
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string ContactNo { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(100)]
        public string WorkingHours { get; set; } = string.Empty;

        public string? GoogleMapUrl { get; set; }
    }
}
