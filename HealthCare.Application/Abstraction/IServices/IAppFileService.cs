using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.AppFile;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IAppFileService
    {
        Task<Result<AppFileResponse>> UploadFile(FileUploadRequest model);
        Task<Result<AppFileResponse>> UpdateFile(FileUpdateRequest model);
        Task<Result<AppFileResponse>> DeleteFile(Guid id);
    }
}
