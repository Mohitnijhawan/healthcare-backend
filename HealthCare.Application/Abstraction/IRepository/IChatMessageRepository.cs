using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.ChatMessage;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IChatMessageRepository:IBaseRepository<ChatMessage>
    {
        Task<IEnumerable<ChatMessageResponse>> GetMessagesByAppointmentId(Guid appointmentId);
        Task<bool> MarkAsRead(Guid appointmentId, Guid userId);

        Task<Guid?> GetUnreadMessageSenderUserId(Guid appointmentId, Guid receiverUserId);
    }
}
