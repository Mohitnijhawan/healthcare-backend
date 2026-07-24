using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Domain.Entities
{
    public class Payment:BaseEntity
    {
        public Guid AppointmentId { get; set; }

        [ForeignKey(nameof(AppointmentId))]
        public Appointment Appointment { get; set; }

        public decimal Amount { get; set; }

        public PaymentStatus Status { get; set; }

        public string? RazorpayOrderId { get; set; }


        public string? RazorpayPaymentId { get; set; }


        public string? RazorpaySignature { get; set; }
    }
}
