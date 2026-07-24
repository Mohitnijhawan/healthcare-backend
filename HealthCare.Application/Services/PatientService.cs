using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.Cache;
using HealthCare.Application.Abstraction.Identity;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IStorageServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.Patient;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services
{
    public class PatientService(IPatientRepository patientRepository, IUnitOfWork unitOfWork, IMapper mapper, IHttpContextService httpContextService, IAuthRepository authRepository,IPrescriptionRepository prescriptionRepository,IAppFileRepository appFileRepository,IStorageService storageService,ICacheService cacheService) : IPatientService
    {
        private const string PatientCacheKey = "patient";
        public async Task<Result<PatientResponse>> AddPatient(PatientRequest model)
        {
            var userId = httpContextService.GetUserId();

            var existingPatient = await patientRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (existingPatient is not null)
            {
                return Result<PatientResponse>.Failure(
                    "Profile already exists",
                    400);
            }

            var user = await authRepository.GetByIdAsync(userId);

            if (user is null)
            {
                return Result<PatientResponse>.Failure(
                    "User not found",
                    404);
            }

            var patient = mapper.Map<Patient>(model);
            patient.UserId = userId;

            await patientRepository.AddAsync(patient);

           
            if (model.file is not null)
            {
               
                if (model.file.Length > 3 * 1024 * 1024)
                {
                    return Result<PatientResponse>.Failure(
                        "File size cannot exceed 3 MB",
                        400);
                }

              
                var allowedTypes = new[]
                {
            "image/jpeg",
            "image/png"
        };

                if (!allowedTypes.Contains(model.file.ContentType))
                {
                    return Result<PatientResponse>.Failure(
                        "Only JPG and PNG images are allowed",
                        400);
                }

                AppFile appFile = new();

                (appFile.FilePath, appFile.FileName)
                    = await storageService.SaveFile(model.file);

                appFile.EntityId = patient.Id;
                appFile.AppModule = Domain.Enums.AppModule.Patient;
                appFile.FileType = model.file.ContentType;

                await appFileRepository.AddAsync(appFile);
            }

            var returnVal = await unitOfWork.SaveChangesAsync();

            if (returnVal > 0)
            {
                await cacheService.RemoveAsync(PatientCacheKey);
                var response = mapper.Map<PatientResponse>(patient);

                response.FullName = user.FullName;
                response.Email = user.Email;
                

                return Result<PatientResponse>.Success(
                    response,
                    "Profile Created Successfully",
                    201);
            }

            return Result<PatientResponse>.Failure(
                "There is an error. Please try again later.",
                500);
        }

        public async Task<Result<PatientResponse>> GetMyProfile()
        {
            var userId = httpContextService.GetUserId();

            var patient = await patientRepository.GetMyProfile(userId);

            if (patient is not null)
            {
                return Result<PatientResponse>.Success(
                    patient,
                    "Profile Details Fetched",
                    200);
            }

            return Result<PatientResponse>.Failure(
                "Profile not found",
                404);
        }

        
        public async Task<Result<PatientResponse>> UpdatePatient(PatientUpdateRequest model)
        {
            var userId = httpContextService.GetUserId();
            var patient = await patientRepository.GetByIdAsync(userId);
            mapper.Map(model, patient);
           var returnVal= await unitOfWork.SaveChangesAsync();
            if(returnVal > 0)
            { 
                var response=mapper.Map<PatientResponse>(patient);
                return Result<PatientResponse>.Success(response, "Your Profile is Updated", 200);
            }
            return Result<PatientResponse>.Failure("Their is an error please try again later...",400);

        }

        public async Task<Result<PatientResponse>> UpdatePatientProfile(PatientUpdateRequest model)
        {
            var userId=httpContextService.GetUserId();
            

            var patient = await patientRepository
                .FirstOrDefaultAsync(x => x.UserId == userId);

            var user = await authRepository.GetByIdAsync(userId);

            patient.Address = model.Address;
            patient.ContactNumber = model.ContactNumber;

            user.FullName = model.FullName;

            await patientRepository.UpdateAsync(patient);
            await authRepository.UpdateAsync(user);

            var returnVal= await unitOfWork.SaveChangesAsync();
            if(returnVal > 0)
            {
                var response = mapper.Map<PatientResponse>(patient);
                response.FullName = user.FullName;
                response.Email = user.Email;
                return Result<PatientResponse>.Success(response, "Your Profile Updated", 200);
            }
            return Result<PatientResponse>.Failure("Their is an error please try again later",500);
        }
    }

    }

