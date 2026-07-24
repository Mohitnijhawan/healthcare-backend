using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IStorageServices;
using Microsoft.AspNetCore.Http;

namespace HealthCare.InfraStructure.StorageServices.LocalStorageService
{
    public class StorageService(string WebRootPath) : IStorageService
    {
        public string GetPhysicalPath() => Path.Combine(WebRootPath, "Files");
        public string GetVirtualPath(string FileName) => "/Files/" + FileName;

        public async Task<(string, string)> SaveFile(IFormFile file)
        {
            var path = GetPhysicalPath();
            var FinalFileName = string.Concat(Guid.CreateVersion7(),Path.GetExtension(file.FileName));
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var finalPath = Path.Combine(path, FinalFileName);
            using var fs = new FileStream(finalPath, FileMode.OpenOrCreate);
            await file.CopyToAsync(fs);
            var virtualPath = GetVirtualPath(FinalFileName);
            return (virtualPath, FinalFileName);
        }

        public async Task<(string, string)> UpdateFile(IFormFile file, string ExistingFileName)
        {
            var path = GetPhysicalPath();
            var oldFilePath = Path.Combine(path, ExistingFileName);
            if (File.Exists(oldFilePath))
            {
                File.Delete(oldFilePath);
            }
            var FinalFileName = string.Concat(Guid.CreateVersion7(), Path.GetExtension(file.FileName));
            string FullPath = Path.Combine(path, FinalFileName);
            using var fs = new FileStream(FullPath, FileMode.Create);
            await file.CopyToAsync(fs);
            var VirtualPath = GetVirtualPath(FinalFileName);
            return (VirtualPath, FinalFileName);
        }

        public string DeleteFile(string FileName)
        {
            var path = GetPhysicalPath();
            if (!string.IsNullOrWhiteSpace(FileName))
            {
                var fullfilename = Path.Combine(path, FileName);
                if (File.Exists(fullfilename))
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    File.Delete(fullfilename);
                    return "Image deleted successfully";
                }
            }
            return "Image deleted successfully";
        }
    }
}
