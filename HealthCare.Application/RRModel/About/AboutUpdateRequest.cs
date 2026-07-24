using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.About
{
    public class AboutUpdateRequest
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Mission { get; set; } = string.Empty;

        public string Vision { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
    }
}
