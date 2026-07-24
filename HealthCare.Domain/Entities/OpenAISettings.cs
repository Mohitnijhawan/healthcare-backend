using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Domain.Entities
{
    public class OpenAISettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gpt-5";
    }
}
