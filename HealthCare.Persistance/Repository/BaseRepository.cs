using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Dapper;
using HealthCare.Application.Abstraction.IRepository;
using HealthCare.Domain.Entities;
using HealthCare.Persistance.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Persistance.Repository
{
    public class BaseRepository<T>(HealthCareDbContext context) : IBaseRepository<T> where T : BaseEntity, new()
    {
        public async Task AddAsync(T model)
        {
            await context.AddAsync(model);
        }

        public async Task DeleteAsync(T model)
        {
           await Task.Run(()=>context.Set<T>().Remove(model));
        }

        public async Task DeleteByIdAsync(Guid id)
        {
            var entity = await context.Set<T>().FindAsync(id);
            await Task.Run(() => context.Remove(entity!));
        }

        public async Task<int> ExecuteAsync(string sql, object? param = null, System.Data.CommandType commandType = System.Data.CommandType.Text, System.Data.IDbTransaction? transaction = null)
        {
            SqlConnection connection = new(context.Database.GetConnectionString());
            return await connection.ExecuteAsync(sql, param, transaction, null, commandType);
        
        }

        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
        {
            return (await context.Set<T>().Where(expression).FirstOrDefaultAsync())!; ;
        }

        public async Task<TEntity?> FirstOrDefaultAsync<TEntity>(string sql, object? param, System.Data.CommandType commandType = System.Data.CommandType.Text, System.Data.IDbTransaction? transaction = null)
        {
            SqlConnection connection = new(context.Database.GetConnectionString());
            return await connection.QueryFirstOrDefaultAsync<TEntity>(sql, param, transaction, null, commandType);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await context.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            return await context.Set<T>().FindAsync(id)!;
        }

        public async Task<IEnumerable<TEntity>> QueryAsync<TEntity>(string sql, object? param = null, System.Data.CommandType commandType = System.Data.CommandType.Text, System.Data.IDbTransaction? transaction = null)
        {
            using SqlConnection connection = new(context.Database.GetConnectionString());
            return await connection.QueryAsync<TEntity>(sql, param, transaction, null, commandType);
        }

        public async Task UpdateAsync(T model)
        {
            await Task.Run(()=>context.Update(model))!;
        }
    }
}
