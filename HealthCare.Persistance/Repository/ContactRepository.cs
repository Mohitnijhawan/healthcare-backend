using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;

namespace HealthCare.Persistance.Repository
{
    public class ContactRepository(HealthCareDbContext context) : BaseRepository<Contact>(context), IContactRepository
    {
        public async Task<bool> UpdateReplyAsync(Guid id, string replyMessage)
        {
            var query = @"
        UPDATE Contacts
        SET 
            ReplyMessage = @ReplyMessage,
            IsReplied = 1,
            RepliedAt = GETUTCDATE()
        WHERE Id = @Id";

            var result = await ExecuteAsync(query, new
            {
                Id = id,
                ReplyMessage = replyMessage
            });

            return result > 0;
        }
    }
}
