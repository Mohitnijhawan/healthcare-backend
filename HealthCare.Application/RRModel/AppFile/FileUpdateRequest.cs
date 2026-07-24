using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace HealthCare.Application.RRModel.AppFile
{
    public class FileUpdateRequest
    {
        public Guid FileId {  get; set; }

        public IFormFile file {  get; set; }
    }
}
