using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;

namespace HealthCare.Persistance.Repository
{
    public class PaymentRepository(HealthCareDbContext context) : BaseRepository<Payment>(context), IPaymentRepository
    {
        public  async Task<Payment> GetByOrderIdAsync(string orderId)
        {
            return await
         FirstOrDefaultAsync(x => x.RazorpayOrderId == orderId);
        }
    }
}
