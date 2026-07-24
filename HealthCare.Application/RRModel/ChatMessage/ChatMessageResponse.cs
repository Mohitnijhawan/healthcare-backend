using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.RRModel.ChatMessage
{
    public class ChatMessageResponse
    {
        public Guid Id { get; set; }

        public Guid SenderUserId { get; set; }

        public Guid ReceiverUserId { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTimeOffset SendAt { get; set; }

        public string SenderName { get; set; }

        public bool IsRead { get; set; }
    }
}
