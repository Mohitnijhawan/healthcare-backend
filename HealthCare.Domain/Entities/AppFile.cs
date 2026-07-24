using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Enums;

namespace HealthCare.Domain.Entities
{
    public class AppFile:BaseEntity
    {
        public Guid EntityId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public AppModule AppModule { get; set; }
    }
}
