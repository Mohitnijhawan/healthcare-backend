using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.Auth
{
    public class SignUpRequest
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }
}
