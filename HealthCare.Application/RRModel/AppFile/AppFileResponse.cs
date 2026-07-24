using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.RRModel.AppFile
{
    public class AppFileResponse
    {
        public Guid Id { get; set; }
        public Guid EntityId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public AppModule AppModule { get; set; }
    }
}
