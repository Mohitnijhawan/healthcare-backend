using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.Abstraction.IStorageServices;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Application.RRModel.AppFile;
using HealthCare.Application.Utility;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services
{
    public class AppFileService(IAppFileRepository appFileRepository,IUnitOfWork unitOfWork,IMapper mapper,IStorageService storageService) : IAppFileService
    {
        public async Task<Result<AppFileResponse>> DeleteFile(Guid id)
        {
            var file = await appFileRepository.GetByIdAsync(id);
            if(file is null)
            {
                return Result<AppFileResponse>.Failure("No such File Found",404);
            }
             storageService.DeleteFile(file.FileName);
            await appFileRepository.DeleteAsync(file);
           var returnVal =  await unitOfWork.SaveChangesAsync();
            if(returnVal > 0)
            {
                var response = mapper.Map<AppFileResponse>(file);
                return Result<AppFileResponse>.Success(response, "File Deleted Successfully", 200);
            }
            return Result<AppFileResponse>.Failure(
               "There is an error please try again later",
               500);
        }

        public async Task<Result<AppFileResponse>> UpdateFile(FileUpdateRequest model)
        {
            var file = await appFileRepository.GetByIdAsync(model.FileId);

            if (file is null)
            {
                return Result<AppFileResponse>.Failure(
                    "No such file found",
                    404);
            }

            if (model.file is null)
            {
                return Result<AppFileResponse>.Failure(
                    "File is required",
                    400);
            }

            if (model.file.ContentType != "image/jpeg")
            {
                return Result<AppFileResponse>.Failure(
                    "Only JPG format is allowed",
                    400);
            }

            (file.FilePath, file.FileName) =
                await storageService.UpdateFile(
                    model.file,
                    file.FileName);

            file.FileType = model.file.ContentType;

            await appFileRepository.UpdateAsync(file);

            var returnVal = await unitOfWork.SaveChangesAsync();

            if (returnVal > 0)
            {
                var response = mapper.Map<AppFileResponse>(file);

                return Result<AppFileResponse>.Success(
                    response,
                    "File updated successfully",
                    200);
            }

            return Result<AppFileResponse>.Failure(
                "There is an error please try again later",
                500);
        }


        public async Task<Result<AppFileResponse>> UploadFile(FileUploadRequest model)
        {
            if (model.file is null)
            {
                return Result<AppFileResponse>.Failure(
                    "File is required",
                    400);
            }

            if (model.file.ContentType != "image/jpeg")
            {
                return Result<AppFileResponse>.Failure(
                    "Only JPG format is allowed",
                    400);
            }

            AppFile file = new();

            (file.FilePath, file.FileName) =
                await storageService.SaveFile(model.file);

            file.EntityId = model.EntityId;
            file.AppModule = model.AppModule;
            file.FileType = model.file.ContentType;

            await appFileRepository.AddAsync(file);

            var returnVal = await unitOfWork.SaveChangesAsync();

            if (returnVal > 0)
            {
                var response = mapper.Map<AppFileResponse>(file);

                return Result<AppFileResponse>.Success(
                    response,
                    "File uploaded successfully",
                    201);
            }

            return Result<AppFileResponse>.Failure(
                "There is an error please try again later",
                500);
        }
    }
}
