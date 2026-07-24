using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IJWTProvider
{
    public interface IJWTProvider
    {
        string GenerateAuthToken(User user);
    }
}
