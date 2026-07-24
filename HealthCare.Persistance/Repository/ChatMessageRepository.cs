using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.RRModel.ChatMessage;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HealthCare.Persistance.Repository
{
    public class ChatMessageRepository(HealthCareDbContext context) : BaseRepository<ChatMessage>(context), IChatMessageRepository
    {
        public async Task<IEnumerable<ChatMessageResponse>> GetMessagesByAppointmentId(Guid appointmentId)
        {
            var query = $@"SELECT
                    cm.Id,
                    cm.SenderUserId,
                    cm.ReceiverUserId,
                    cm.Message,
                    cm.SendAt,
                    u.FullName AS SenderName,
                    cm.IsRead
                FROM ChatMessages cm
                INNER JOIN Users u
                    ON cm.SenderUserId = u.Id
                WHERE cm.AppointmentId = @appointmentId
                ORDER BY cm.SendAt;";
            return await QueryAsync<ChatMessageResponse>(query,new {appointmentId})!;

        }

        public  async Task<Guid?> GetUnreadMessageSenderUserId(Guid appointmentId, Guid receiverUserId)
        {
            var query = @"
        SELECT TOP 1 SenderUserId
        FROM ChatMessages
        WHERE AppointmentId = @AppointmentId
        AND ReceiverUserId = @ReceiverUserId
        AND IsRead = 0";

            return await FirstOrDefaultAsync<Guid?>(
                query,
                new
                {
                    AppointmentId = appointmentId,
                    ReceiverUserId = receiverUserId
                });
        }

        public async Task<bool> MarkAsRead(Guid appointmentId, Guid userId)
        {
            var query = @"
        UPDATE ChatMessages
        SET IsRead = 1
        WHERE AppointmentId = @AppointmentId
        AND ReceiverUserId = @UserId
        AND IsRead = 0";

            var result = await ExecuteAsync(query, new
            {
                AppointmentId = appointmentId,
                UserId = userId
            });

            return result > 0;
        }
    }
}
