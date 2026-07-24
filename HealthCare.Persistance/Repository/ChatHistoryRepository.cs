using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Persistance.Repository
{
    public class ChatHistoryRepository(HealthCareDbContext context) : BaseRepository<ChatClearHistory>(context), IChatClearHistoryRepository
    {
       
       public async Task<bool> ClearChat(Guid appointmentId, Guid userId)
        {
            var query = @"
            IF EXISTS
            (
                SELECT 1
                FROM ChatClearHistory
                WHERE AppointmentId = @AppointmentId
                AND UserId = @UserId
            )
            BEGIN
                UPDATE ChatClearHistory
                SET ClearedAt = @ClearedAt
                WHERE AppointmentId = @AppointmentId
                AND UserId = @UserId
            END
            ELSE
            BEGIN
        INSERT INTO ChatClearHistory
        (
            Id,
            AppointmentId,
            UserId,
            ClearedAt
        )
        VALUES
        (
            @Id,
            @AppointmentId,
            @UserId,
            @ClearedAt
        )
    END";

          var result= await ExecuteAsync(query, new
            {
                Id = Guid.CreateVersion7(),
                AppointmentId = appointmentId,
                UserId = userId,
                ClearedAt = DateTimeOffset.UtcNow
            });
            return result > 0;
        }


        public async Task<ChatClearHistory?> GetChatClearHistory(Guid appointmentId, Guid userId)
        {
            var query = @"
        SELECT *
        FROM ChatClearHistory
        WHERE AppointmentId = @AppointmentId
        AND UserId = @UserId";

            return await FirstOrDefaultAsync<ChatClearHistory>(
                query,
                new
                {
                    AppointmentId = appointmentId,
                    UserId = userId
                });
        }
    }
}
