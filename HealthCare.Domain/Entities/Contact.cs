using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HealthCare.Domain.Entities
{
    public class Contact:BaseEntity
    {
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string ContactNo { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public string? ReplyMessage { get; set; }

        public bool IsReplied { get; set; } = false;

        public DateTimeOffset? RepliedAt { get; set; }
    }
}
