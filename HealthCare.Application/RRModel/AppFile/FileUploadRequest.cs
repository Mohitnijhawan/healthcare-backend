using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace HealthCare.Application.RRModel.AppFile
{
    public class FileUploadRequest
    {
        public Guid EntityId {  get; set; }

        public IFormFile file { get; set; }

        public AppModule AppModule { get; set; }

    }
}
