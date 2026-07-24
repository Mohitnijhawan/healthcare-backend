using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.Abstraction.IEmailService
{
    public class EmailRequest
    {
        public string To { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;
    }
}
