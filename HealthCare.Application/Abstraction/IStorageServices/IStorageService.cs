using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace HealthCare.Application.Abstraction.IStorageServices
{
    public interface IStorageService
    {
        Task<(string, string)> SaveFile(IFormFile file);
        Task<(string, string)> UpdateFile(IFormFile file,string ExistingFileName);
        string DeleteFile(string FileName);

    }
}
