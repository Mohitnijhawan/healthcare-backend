using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.ChatMessage
{
    public class ChatMessageRequest
    {
        public Guid AppointmentId { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
