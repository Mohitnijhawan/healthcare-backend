using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HealthCare.Domain.Entities
{
    public class ChatMessage : BaseEntity
    {
        public Guid AppointmentId { get; set; }

        [ForeignKey(nameof(AppointmentId))]
        public Appointment Appointment { get; set; } = null!;

        public Guid SenderUserId { get; set; }

        public Guid ReceiverUserId { get; set; }

        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        public DateTimeOffset SendAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
