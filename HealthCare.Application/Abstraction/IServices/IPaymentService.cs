using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Payment;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IPaymentService
    {
        Task<Result<PaymentResponse>> CreatePayment(Guid id);

        Task<Result<bool>> VerifyPayment(VerifyPaymentRequest model);
    }
}
