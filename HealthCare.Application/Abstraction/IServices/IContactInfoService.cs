using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.ContactInfo;
using HealthCare.Application.RRModel.ServicesProvide;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IContactInfoService
    {
        Task<Result<ContactInfoResponse>> AddContact(ContactInfoRequest model);

        Task<Result<IEnumerable<ContactInfoResponse>>> GetAllContactInfo();

        Task<Result<ContactInfoResponse>> GetContactInfoById(Guid id);

        Task<Result<ContactInfoResponse>> DeleteContactInfo(Guid id);

        Task<Result<ContactInfoResponse>> UpdateContactInfo(ContactUpdateRequest model);
    }
}
