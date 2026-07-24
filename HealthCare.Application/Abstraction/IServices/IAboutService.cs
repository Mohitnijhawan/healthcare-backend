using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.About;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IAboutService
    {
        Task<Result<AboutResponse>> AddAbout(AboutRequest model);

        Task<Result<IEnumerable<AboutResponse>>> GetAbouts();

        Task<Result<AboutResponse>> GetAboutById(Guid id);

        Task<Result<AboutResponse>> UpdateAbout(AboutUpdateRequest model);

        Task<Result<AboutResponse>> DeleteAbout(Guid id);
    }
}
