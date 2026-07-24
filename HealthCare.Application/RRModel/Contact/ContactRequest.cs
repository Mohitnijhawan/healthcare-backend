using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HealthCare.Application.RRModel.Contact
{
    public class ContactRequest
    {
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string ContactNo { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }

    public class ContactResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string ContactNo { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string? ReplyMessage { get; set; }

        public bool IsReplied { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? RepliedAt { get; set; }
    }

    public class ContactReplyRequest
    {
        public Guid ContactId { get; set; }

        public string ReplyMessage { get; set; } = string.Empty;
    }
}
