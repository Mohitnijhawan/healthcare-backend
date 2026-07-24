using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using HealthCare.Application.Abstraction.IUnitOfWork;
using HealthCare.Persistance.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace HealthCare.Persistance.Repository
{
    public class UnitOfWork(HealthCareDbContext context) : IUnitOfWork
    {
        public IDbTransaction BeginTransaction()
        {
            return context.Database.BeginTransaction().GetDbTransaction();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
    }
}
