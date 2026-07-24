using System;
using System.Collections.Generic;
using System.Data;
using System.Linq.Expressions;
using System.Text;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Abstraction.IRepository
{
    public interface IBaseRepository<T> where T:BaseEntity,new()
    {
        Task AddAsync(T model);

        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
        Task<T> GetByIdAsync(Guid id);

        Task<IEnumerable<T>> GetAllAsync();

        Task DeleteByIdAsync(Guid id);

        Task UpdateAsync(T model);
        Task DeleteAsync(T model);

        Task<IEnumerable<TEntity>> QueryAsync<TEntity>(string sql, object? param = default, CommandType commandType = CommandType.Text, IDbTransaction? transaction = null);
        Task<int> ExecuteAsync(string sql, object? param = default, CommandType commandType = CommandType.Text, IDbTransaction? transaction = null);

        Task<TEntity?> FirstOrDefaultAsync<TEntity>(string sql, object? param, CommandType commandType = CommandType.Text, IDbTransaction? transaction = null);

    }
}
