using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.About;
using HealthCare.Application.RRModel.ContactInfo;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services
{
    public class ContactInfoService(IContactInfoRepository contactInfoRepository,IMapper mapper,IUnitOfWork unitOfWork,ICacheService cacheService) : IContactInfoService
    {
        private const string ContactInfoCacheKey = "contactinfo";
        public async Task<Result<ContactInfoResponse>> AddContact(ContactInfoRequest model)
        {
            var contactInfo = mapper.Map<ContactInfo>(model);
            await contactInfoRepository.AddAsync(contactInfo);
            var returnVal = await unitOfWork.SaveChangesAsync();
            if (returnVal > 0)
            {
                await cacheService.RemoveAsync(ContactInfoCacheKey);
                var response = mapper.Map<ContactInfoResponse>(contactInfo);
                return Result<ContactInfoResponse>.Success(response, "ContactInfo Added Successfully", 201);
            }
            return Result<ContactInfoResponse>.Failure("Their is an error performing the operation try again later", 400);
        }

        public async Task<Result<ContactInfoResponse>> DeleteContactInfo(Guid id)
        {
            var contactInfo = await contactInfoRepository.GetByIdAsync(id);
            if (contactInfo is null)
            {
                return Result<ContactInfoResponse>.Failure("No ContactInfo To Delete", 400);
            }
            await contactInfoRepository.DeleteByIdAsync(id);
            var returnVal = await unitOfWork.SaveChangesAsync();
            if (returnVal > 0)
            {
                await cacheService.RemoveAsync(ContactInfoCacheKey);
                var response = mapper.Map<ContactInfoResponse>(contactInfo);
                return Result<ContactInfoResponse>.Success(response, "ContactInfo Deleted Successfully", 200);
            }
            return Result<ContactInfoResponse>.Failure("Error in deleting ContactInfo try again later...", 400);
        }

        public async  Task<Result<IEnumerable<ContactInfoResponse>>> GetAllContactInfo()
        {
            var cacheResponse = await cacheService.GetAsync<IEnumerable<ContactInfoResponse>>(ContactInfoCacheKey);
            if(cacheResponse is not null)
            {
                return Result<IEnumerable<ContactInfoResponse>>.Success(cacheResponse, "Contacts Fetched", 200);
            }
            var contactInfos = await contactInfoRepository.GetAllAsync();
            if (contactInfos is null)
            {
                return Result<IEnumerable<ContactInfoResponse>>.Failure("No ContactInfo Found", 500);
            }
            var response = mapper.Map<IEnumerable<ContactInfoResponse>>(contactInfos);
            await cacheService.SetAsync(ContactInfoCacheKey, response, TimeSpan.FromMinutes(30));
            return Result<IEnumerable<ContactInfoResponse>>.Success(response, "ContactsInfo Fetched Successfully", 200);
        }

        public async  Task<Result<ContactInfoResponse>> GetContactInfoById(Guid id)
        {
            var contactInfo = await contactInfoRepository.GetByIdAsync(id);
            if (contactInfo is null)
            {
                return Result<ContactInfoResponse>.Failure("No Specific ContactInfo Found", 400);
            }
            var response = mapper.Map<ContactInfoResponse>(contactInfo);
            return Result<ContactInfoResponse>.Success(response, "Specific ContactInfo Found", 200);
        }

        public async Task<Result<ContactInfoResponse>> UpdateContactInfo(ContactUpdateRequest model)
        {
            var contactInfo = await contactInfoRepository.GetByIdAsync(model.Id);
            mapper.Map(model, contactInfo);
            await contactInfoRepository.UpdateAsync(contactInfo);
            var returnVal = await unitOfWork.SaveChangesAsync();
            if (returnVal > 0)
            {
                await cacheService.RemoveAsync(ContactInfoCacheKey);
                var response = mapper.Map<ContactInfoResponse>(contactInfo);
                return Result<ContactInfoResponse>.Success(response, "ContactInfo Updated Successfully", 201);
            }
            return Result<ContactInfoResponse>.Failure("Their is an error performing the operation try again later", 400);
        }
    }
}
