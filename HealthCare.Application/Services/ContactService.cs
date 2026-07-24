using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.IEmailService;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.Abstraction.TemplateRenderer;
using HealthCare.Application.Common.StaticContent;
using HealthCare.Application.RRModel.Contact;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace HealthCare.Application.Services
{
    public class ContactService(IUnitOfWork unitOfWork,IMapper mapper,IContactRepository contactRepository,IEmailService emailService,IEmailTemplateRenderer emailTemplateRenderer,ICacheService cacheService) : IContactService
    {
        private const string ContactCacheKey = "contact";
        public async Task<Result<ContactResponse>> AddContact(ContactRequest model)
        {
            var contact = mapper.Map<Contact>(model);
            await contactRepository.AddAsync(contact);
           var returnVal= await unitOfWork.SaveChangesAsync();
            if(returnVal > 0)
            {
                await cacheService.RemoveAsync(ContactCacheKey);
                var response=mapper.Map<ContactResponse>(contact);
                return Result<ContactResponse>.Success(response,"Thank you for contacting HealthCare. We have received your message and our team will get back to you soon.",200);
            }
            return Result<ContactResponse>.Failure("Their is an error performing your request at this time try again later", 500);
        }

        public async Task<Result<ContactResponse>> DeleteContact(Guid id)
        {
            var contact = await contactRepository.GetByIdAsync(id);
            if (contact is null)
            {
                return Result<ContactResponse>.Failure("Contact Not Found");
            }
            await contactRepository.DeleteByIdAsync(id);
            var returnValue = await unitOfWork.SaveChangesAsync();
            if (returnValue > 0)
            {
                await cacheService.RemoveAsync(ContactCacheKey);
                var result = mapper.Map<ContactResponse>(contact);
                return Result<ContactResponse>.Success(result, "Contact Deleted Succesfully");
            }
            return Result<ContactResponse>.Failure("Not Deleted Check Again", StatusCodes.Status400BadRequest);
        }

        public async Task<Result<IEnumerable<ContactResponse>>> GetAllContacts()
        {
            var cacheResponse = await cacheService.GetAsync<IEnumerable<ContactResponse>>(ContactCacheKey);
            if(cacheResponse is not null)
            {
                return Result<IEnumerable<ContactResponse>>.Success(cacheResponse, "Contacts Fetched", 200);
            }
            var contacts = await contactRepository.GetAllAsync();
            if(contacts is not null)
            {
                var response = mapper.Map<IEnumerable<ContactResponse>>(contacts).OrderByDescending(x=>x.Id);
                await cacheService.SetAsync(ContactCacheKey, response,TimeSpan.FromMinutes(30));
                return Result<IEnumerable<ContactResponse>>.Success(response, "Contacts Fetched", 200);
            }
            return Result<IEnumerable<ContactResponse>>.Failure("Their is an error fetching try again later",500);
        }

        public async Task<Result<ContactResponse>> GetContactById(Guid id)
        {
            var contactById = await contactRepository.GetByIdAsync(id);
            if (contactById is not null)
            {
                var result = mapper.Map<ContactResponse>(contactById);
                return Result<ContactResponse>.Success(result, "Here is your expected contact");
            }
            return Result<ContactResponse>.Failure("Not Found try again later", StatusCodes.Status404NotFound);
        }

        public async Task<Result<string>> ReplyAsync(ContactReplyRequest request)
        {
            var contact = await contactRepository.GetByIdAsync(request.ContactId);

            if (contact == null)
                return Result<string>.Failure("Contact not found");


            var updated = await contactRepository.UpdateReplyAsync(
                request.ContactId,
                request.ReplyMessage
            );


            if (!updated)
                return Result<string>.Failure("Reply failed");

            var renderTemplate = await emailTemplateRenderer.GetEmailTemplateAsync(EmailTemplateNames.ContactReply);

            var emailTemplate = renderTemplate.Replace(ContactReplyContent.Name, contact.Name).Replace(ContactReplyContent.ReplyMessage, request.ReplyMessage);

            await emailService.SendEmailAsync(new EmailRequest
            {
                To=contact.Email,
                Body=emailTemplate,
                Subject=ContactReplyContent.Subject
            });

            return Result<string>.Success(
                "Reply sent successfully"
            );
        }
    }

    }

