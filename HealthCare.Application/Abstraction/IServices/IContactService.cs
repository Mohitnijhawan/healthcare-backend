using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.Contact;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IContactService
    {
        Task<Result<ContactResponse>> AddContact(ContactRequest model);

        Task<Result<IEnumerable<ContactResponse>>> GetAllContacts();

        Task<Result<ContactResponse>> GetContactById(Guid id);

        Task<Result<ContactResponse>> DeleteContact(Guid id);

        Task<Result<string>> ReplyAsync(ContactReplyRequest request);
    }
}
