using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.Payment;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController(IPaymentService paymentService) : ControllerBase
    {
        [Authorize]
        [HttpPost("create-payment/{id:guid}")]
        public async Task<Result<PaymentResponse>>
    CreatePayment(Guid id)
        {
            return await paymentService
                .CreatePayment(id);
        }


        [Authorize]
        [HttpPost("verify-payment")]
        public async Task<Result<bool>> VerifyPayment(VerifyPaymentRequest model)
        {
            return await paymentService.VerifyPayment(model);
         }
    }
}
