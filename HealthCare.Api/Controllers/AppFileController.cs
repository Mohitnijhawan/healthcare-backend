using HealthCare.Application.Abstraction.IServices;
using HealthCare.Application.RRModel.AppFile;
using HealthCare.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppFileController(IAppFileService appFileService) : ControllerBase
    {
        [Authorize]
        [HttpPost("upload-file")]
        public async Task<Result<AppFileResponse>> UploadFile([FromForm] FileUploadRequest model)
        {
            return await appFileService.UploadFile(model);
        }

        [Authorize]
        [HttpPut("update-file")]
        public async Task<Result<AppFileResponse>> UpdateFile([FromForm] FileUpdateRequest model)
        {
            return await appFileService.UpdateFile(model);
        }

        [Authorize]
        [HttpDelete("delete-file/{id:guid}")]
        public async Task<Result<AppFileResponse>> DeleteFile(Guid id)
        {
            return await appFileService.DeleteFile(id);
        }

    }
}
