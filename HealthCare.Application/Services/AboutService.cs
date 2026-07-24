using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.About;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services
{
    public class AboutService(IUnitOfWork unitOfWork,IMapper mapper,IAboutRepository aboutRepository,ICacheService cacheService) : IAboutService
    {
        private const string AboutCacheKey = "abouts";
        public async Task<Result<AboutResponse>> AddAbout(AboutRequest model)
        {
            var about = mapper.Map<About>(model);
            await aboutRepository.AddAsync(about);
          var returnVal= await unitOfWork.SaveChangesAsync();
            if(returnVal > 0)
            {
                await cacheService.RemoveAsync(AboutCacheKey);
                var response = mapper.Map<AboutResponse>(about);
                return Result<AboutResponse>.Success(response, "About Added Successfully", 201);
            }
            return Result<AboutResponse>.Failure("Their is an error performing the operation try again later", 400);
        }

        public async  Task<Result<AboutResponse>> DeleteAbout(Guid id)
        {
            var about = await aboutRepository.GetByIdAsync(id);
            if(about is null)
            {
                return Result<AboutResponse>.Failure("No Info About To Delete", 400);
            }
            await aboutRepository.DeleteByIdAsync(id);
            var returnVal=await unitOfWork.SaveChangesAsync();
            if(returnVal > 0)
            {
                await cacheService.RemoveAsync(AboutCacheKey);

                var response = mapper.Map<AboutResponse>(about);
                return Result<AboutResponse>.Success(response, "About Deleted Successfully", 200);
            }
            return Result<AboutResponse>.Failure("Error in deleting About try again later...", 400);
        }

        public async Task<Result<AboutResponse>> GetAboutById(Guid id)
        {
            var about = await aboutRepository.GetByIdAsync(id);
            if (about is null)
            {
                return Result<AboutResponse>.Failure("No Specific About Found", 400);
            }
            var response = mapper.Map<AboutResponse>(about);
            return Result<AboutResponse>.Success(response, "Specific About Found", 200);
        }

        public async Task<Result<IEnumerable<AboutResponse>>> GetAbouts()
        {
            var cacheResult = await cacheService.GetAsync<IEnumerable<AboutResponse>>(AboutCacheKey);
            if(cacheResult is not null)
            {
                return Result<IEnumerable<AboutResponse>>.Success(cacheResult, "Abouts From Cache Fetched", 200);
            }

            var abouts = await aboutRepository.GetAllAsync();
            if(abouts is null)
            {
                return Result<IEnumerable<AboutResponse>>.Failure("No Abouts Found", 500);
            }
            var response = mapper.Map<IEnumerable<AboutResponse>>(abouts);
            await cacheService.SetAsync(AboutCacheKey, response,TimeSpan.FromMinutes(30));

            return Result<IEnumerable<AboutResponse>>.Success(response, "Abouts Fetched Successfully", 200);

        }

        public async  Task<Result<AboutResponse>> UpdateAbout(AboutUpdateRequest model)
        {
            var about = await aboutRepository.GetByIdAsync(model.Id);
            mapper.Map(model, about);
            await aboutRepository.UpdateAsync(about);
           var returnVal= await unitOfWork.SaveChangesAsync();
            if (returnVal > 0)
            {
                await cacheService.RemoveAsync(AboutCacheKey);

                var response = mapper.Map<AboutResponse>(about);
                return Result<AboutResponse>.Success(response, "About Updated Successfully", 201);
            }
            return Result<AboutResponse>.Failure("Their is an error performing the operation try again later", 400);
        }
    }
}
