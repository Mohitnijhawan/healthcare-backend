using System;
using System.Collections.Generic;
using System.Text;

namespace HealthCare.Application.Abstraction.Identity
{
    public interface IHttpContextService
    {
        Guid GetUserId();
    }
}
