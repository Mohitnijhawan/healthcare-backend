using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.About;
using HealthCare.Application.RRModel.ServicesProvide;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services
{
    public class ServicesProvideService(IServicesProvideRepository servicesProvideRepository,IMapper mapper,IUnitOfWork unitOfWork,ICacheService cacheService) : IServicesProvideService
    {
        private const string ServiceProvideCacheKey = "services";
        public async Task<Result<ServicesProvideResponse>> AddService(ServicesProvideRequest model)
        {
            var serviceProvide = mapper.Map<ServicesProvide>(model);
            await servicesProvideRepository.AddAsync(serviceProvide);
            var returnVal=await unitOfWork.SaveChangesAsync();
            if(returnVal > 0)
            {
                await cacheService.RemoveAsync(ServiceProvideCacheKey);
                var response=mapper.Map<ServicesProvideResponse>(serviceProvide);
                return Result<ServicesProvideResponse>.Success(response, "Services Added Successfully", 201);
            }

            return Result<ServicesProvideResponse>.Failure("Their is an error in adding service try again later..", 400);
        }

        public async  Task<Result<ServicesProvideResponse>> DeleteContact(Guid id)
        {
            var servicesProvide = await servicesProvideRepository.GetByIdAsync(id);
            if (servicesProvide is null)
            {
                return Result<ServicesProvideResponse>.Failure("No Services To Delete", 400);
            }
            await servicesProvideRepository.DeleteByIdAsync(id);
            var returnVal = await unitOfWork.SaveChangesAsync();
            if (returnVal > 0)
            {
                await cacheService.RemoveAsync(ServiceProvideCacheKey);

                var response = mapper.Map<ServicesProvideResponse>(servicesProvide);
                return Result<ServicesProvideResponse>.Success(response, "Services Deleted Successfully", 200);
            }
            return Result<ServicesProvideResponse>.Failure("Error in deleting Services try again later...", 400);
        }

        public async Task<Result<IEnumerable<ServicesProvideResponse>>> GetAllServices()
        {

            var cacheResponse=await cacheService.GetAsync<IEnumerable<ServicesProvideResponse>>(ServiceProvideCacheKey);
            if(cacheResponse is not null)
            {
                return Result<IEnumerable<ServicesProvideResponse>>.Success(cacheResponse, "Services from Cache fetched", 200);
            }
            var servicesProvides = await servicesProvideRepository.GetAllAsync();
            if (servicesProvides is null)
            {
                return Result<IEnumerable<ServicesProvideResponse>>.Failure("No Services Found", 500);
            }
            var response = mapper.Map<IEnumerable<ServicesProvideResponse>>(servicesProvides);
            await cacheService.SetAsync(ServiceProvideCacheKey, response, TimeSpan.FromMinutes(30));
            return Result<IEnumerable<ServicesProvideResponse>>.Success(response, "Services Fetched Successfully", 200);

        }

        public  async Task<Result<ServicesProvideResponse>> GetServiceById(Guid id)
        {
            var servicesProvide = await servicesProvideRepository.GetByIdAsync(id);
            if (servicesProvide is null)
            {
                return Result<ServicesProvideResponse>.Failure("No Specific Service Found", 400);
            }
            var response = mapper.Map<ServicesProvideResponse>(servicesProvide);
            return Result<ServicesProvideResponse>.Success(response, "Specific Service Found", 200);
        }

        public async Task<Result<ServicesProvideResponse>> UpdateService(ServicesProvideUpdateRequest model)
        {
            var servicesProvide = await servicesProvideRepository.GetByIdAsync(model.Id);
            mapper.Map(model, servicesProvide);
            await servicesProvideRepository.UpdateAsync(servicesProvide);
            var returnVal = await unitOfWork.SaveChangesAsync();
            if (returnVal > 0)
            {
                await cacheService.RemoveAsync(ServiceProvideCacheKey);
                var response = mapper.Map<ServicesProvideResponse>(servicesProvide);
                return Result<ServicesProvideResponse>.Success(response, "Service Updated Successfully", 201);
            }
            return Result<ServicesProvideResponse>.Failure("Their is an error performing the operation try again later",400);
        }
    }
}
