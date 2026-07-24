using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HealthCare.Domain.Entities
{
    public class ChatClearHistory:BaseEntity
    {
        public Guid AppointmentId { get; set; }

        [ForeignKey(nameof(AppointmentId))]
        public Appointment? Appointment { get; set; }
         
        public Guid UserId {  get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        public DateTimeOffset ClearedAt { get; set; }
    }
}
