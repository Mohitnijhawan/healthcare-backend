using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IGroqService
    {
        Task<string> GetCompletionAsync(string prompt);
    }
}
