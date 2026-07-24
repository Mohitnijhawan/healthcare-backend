using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.Identity;
using HealthCare.InfraStructure.JWTProvider;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Connections.Features;

namespace HealthCare.InfraStructure.Identity
{
    public class HttpContextService(IHttpContextAccessor httpContext) : IHttpContextService
    {
        public Guid GetUserId()
        {
            var strId = httpContext.HttpContext?.User?.Claims?.FirstOrDefault(x => x.Type == UserClaims.UserId)?.Value;
            if(Guid.TryParse(strId,out Guid userId)) return userId;
            return Guid.Empty;
        }
    }
}
