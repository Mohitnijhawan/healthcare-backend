using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.ChatMessage;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IChatService
    {
        Task SendMessageAsync(Guid receiverUserId, ChatMessageResponse message);

        Task MessageSeenAsync(Guid senderUserId, Guid appointmentId);
    }
}
