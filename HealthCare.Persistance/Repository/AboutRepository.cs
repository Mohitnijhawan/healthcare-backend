using System;
using System.Collections.Generic;
using System.Text;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;

namespace HealthCare.Persistance.Repository
{
    public class AboutRepository(HealthCareDbContext context):BaseRepository<About>(context),IAboutRepository
    {
    }
}
