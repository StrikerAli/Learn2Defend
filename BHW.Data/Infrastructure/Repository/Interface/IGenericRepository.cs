using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository.Interface
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        DbSet<T> Table { get; }
        Task<ServiceResponse<T>> Add(T entity);
        Task<ServiceResponse<T>> Update(T entity);
        Task<ServiceResponse<T>> Delete(Int64 id);
        Task<ServiceResponse<T>> Delete(Guid rowId);
        Task<ServiceResponse<List<T>>> AddMultiple(IEnumerable<T> entities);
        Task<bool> DeletePermanently(T entity);
        Task<T> GetById(Int64 id);
        Task<T> GetByRowId(Guid rowId);
        Task<T> GetFirst(Expression<Func<T, bool>> predicate);
        Task<IQueryable<T>> GetAll();
        Task<IQueryable<T>> GetAll(Expression<Func<T, bool>> predicate);
        IQueryable<T> GetAvailable();
        Task<T> GetByIdWithNavigations(Int64 id);
        Task<IQueryable<T>> GetAllWithNavigations(Expression<Func<T, bool>> predicate);
    }
}
