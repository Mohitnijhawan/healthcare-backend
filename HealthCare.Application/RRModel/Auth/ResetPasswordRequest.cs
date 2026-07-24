using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.Auth
{
    public class ResetPasswordRequest
    {
        public string Email { get; set; }

        public int Otp {  get; set; }

        public string NewPassword { get; set; }
    }
}
