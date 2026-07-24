using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.RRModel.Payment
{
    public class PaymentRequest
    {
        public Guid AppointmentId { get; set; }
    }


    public class PaymentResponse
    {
        public string OrderId { get; set; } = string.Empty;

        public string KeyId { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
