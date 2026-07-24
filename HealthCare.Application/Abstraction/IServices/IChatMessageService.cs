using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.ChatMessage;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IChatMessageService
    {
        Task<Result<ChatMessageResponse>> SendMessage(ChatMessageRequest model);

        Task<Result<IEnumerable<ChatMessageResponse>>> GetMessages(Guid appointmentId);

        Task<Result<string>> MarkMessageAsRead(Guid appointmentId);

        Task<Result<string>> ClearChat(Guid appointmentId);
    }
}
