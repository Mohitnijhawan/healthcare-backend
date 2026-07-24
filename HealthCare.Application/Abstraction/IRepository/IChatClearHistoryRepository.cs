using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IChatClearHistoryRepository : IBaseRepository<ChatClearHistory>
    {
        Task<bool> ClearChat(Guid appointmentId, Guid userId);

        Task<ChatClearHistory> GetChatClearHistory(Guid appointmentId, Guid userId);
    }
}
