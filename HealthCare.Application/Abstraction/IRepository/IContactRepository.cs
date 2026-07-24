using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IContactRepository:IBaseRepository<Contact>
    {
        Task<bool> UpdateReplyAsync(Guid id, string replyMessage);
    }
}
