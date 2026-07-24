using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.RRModel.ServicesProvide;
using HealthCare.Application.Utility;

namespace HealthCare.Application.Abstraction.IServices
{
    public interface IServicesProvideService
    {
        Task<Result<ServicesProvideResponse>> AddService(ServicesProvideRequest model);

        Task<Result<IEnumerable<ServicesProvideResponse>>> GetAllServices();

        Task<Result<ServicesProvideResponse>> GetServiceById(Guid id);

        Task<Result<ServicesProvideResponse>> DeleteContact(Guid id);

        Task<Result<ServicesProvideResponse>> UpdateService(ServicesProvideUpdateRequest model);
    }
}
