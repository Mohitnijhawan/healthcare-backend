using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HealthCare.Domain.Entities
{
    public class About: BaseEntity
    {
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Mission { get; set; } = string.Empty;

        public string Vision { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
    }
}
