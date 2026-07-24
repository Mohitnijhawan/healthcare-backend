using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.Abstraction.TemplateRenderer
{
    public interface IEmailTemplateRenderer
    {
        Task<string> GetEmailTemplateAsync(string templateName);
    }
}
