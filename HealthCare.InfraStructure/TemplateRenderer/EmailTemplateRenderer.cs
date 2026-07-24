using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HealthCare.Application.Abstraction.TemplateRenderer;

namespace HealthCare.InfraStructure.TemplateRenderer
{
    public class EmailTemplateRenderer : IEmailTemplateRenderer
    {
        public async Task<string> GetEmailTemplateAsync(string templateName)
        {
            var assemblyLocation = Assembly.GetExecutingAssembly().Location;
            string? assemblyDirectory = Path.GetDirectoryName(assemblyLocation);

            var templateFolder = Path.Combine(assemblyDirectory!, "EmailTemplates");

            string templatePath = Path.Combine(templateFolder, templateName);
            if (!File.Exists(templatePath))
                return string.Empty;

            return await Task.Run(() => File.ReadAllText(templatePath));
        }
    }
}
