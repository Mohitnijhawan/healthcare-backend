using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IPaymentRepository:IBaseRepository<Payment>
    {
        Task<Payment> GetByOrderIdAsync(string orderId);
    }
}
