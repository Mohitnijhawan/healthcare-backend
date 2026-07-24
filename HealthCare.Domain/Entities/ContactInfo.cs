using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HealthCare.Domain.Entities
{
    public class ContactInfo:BaseEntity
    {
        [MaxLength(100)]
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
