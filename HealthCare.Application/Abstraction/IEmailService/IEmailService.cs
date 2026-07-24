using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.Abstraction.IEmailService
{
    public interface IEmailService
    {
        Task SendEmailAsync(EmailRequest model);
    }
}
