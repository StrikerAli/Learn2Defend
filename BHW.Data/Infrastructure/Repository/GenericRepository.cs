using BHW.Common.ResponseModel;
using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository
{
    public class GenericRepository<T> : IGenericRepository<T>  where T : BaseEntity
    {
        protected readonly DbContext _context;
        protected readonly IConfiguration _configuration;
        protected readonly IHttpContextAccessor _httpContextAccessor;
        public DbSet<T> Table { get; set; }
        public GenericRepository(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            Table = context.Set<T>();
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;


        }

        public async Task<ServiceResponse<T>> Add(T entity)
        {
            entity.DateCreated = DateTime.UtcNow;
            var e = Table.Add(entity);
            await _context.SaveChangesAsync();
            return new ServiceResponse<T> { Data = e.Entity};
        }

        public async Task<ServiceResponse<List<T>>> AddMultiple(IEnumerable<T> entities)
        {
            var e = entities.Select(x => { x.DateCreated = DateTime.UtcNow; return x; });
            Table.AddRange(e);
            await _context.SaveChangesAsync();
            var response = new ServiceResponse<List<T>>();
            response.Data = e.ToList();
            return response;
        }

        public async Task<ServiceResponse<T>> Delete(Int64 id)
        {
            var entity = await GetById(id);
            entity.DateDeleted = DateTime.UtcNow;
            entity.IsDeleted = true;
            return await Update(entity);
        }

        public async Task<ServiceResponse<T>> Delete(Guid rowId)
        {
            var entity = await GetByRowId(rowId);
            entity.DateDeleted = DateTime.UtcNow;
            entity.IsDeleted = true;
            return await Update(entity);
        }

        public async Task<bool> DeletePermanently(T entity)
        {
            Table.Remove(entity);
            return await Save();
        }
        public async Task<ServiceResponse<T>> Update(T entity)
        {
            entity.DateUpdated = DateTime.UtcNow;
            var e = Table.Attach(entity);
            //var currentState = _context.Entry(entity).State;
            //if (currentState == EntityState.Unchanged)
            //{
            //    context.Entry(entity).State = EntityState.Modified;
            //}
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return new ServiceResponse<T> { Data = entity, Message = "User Updated Successfully!" };
        }
        public async Task<IQueryable<T>> GetAll()
        {
            return Table.AsNoTracking().Where(x=>!x.IsDeleted && x.IsActive);
        }

        public async Task<IQueryable<T>> GetAll(Expression<Func<T, bool>> predicate)
        {
            return Table.AsNoTracking().Where(predicate);
        }

        public IQueryable<T> GetAvailable()
        {
            return Table.Where(x => x.IsDeleted == false);
        }

        public async Task<T> GetById(Int64 id)
        {
            return await GetFirst(x => x.Id == id);
        }

        public async Task<T> GetByRowId(Guid rowId)
        {
            return await GetFirst(x => x.RowId == rowId);
        }

        public async Task<T> GetFirst(Expression<Func<T, bool>> predicate)
        {
            if(predicate != null)
            {
                var entites = GetAvailable().Where(predicate);
                return await entites.FirstOrDefaultAsync();
            }
            return null;
        }
        public async Task<T> GetByIdWithNavigations(Int64 id)
        {
            var entityType = _context.Model.FindEntityType(typeof(T));
            var navigations = entityType.GetNavigations().Select(n => n.Name).ToList();
            var query = Table.AsQueryable().Where(x=> x.Id == id);
            foreach (var navigationProperty in navigations)
            {
                query = query.Include(navigationProperty);
            }
            return query.FirstOrDefault();
        }
        public async Task<IQueryable<T>> GetAllWithNavigations(Expression<Func<T,bool>> predicate)
        {
            var entityType = _context.Model.FindEntityType(typeof(T));
            var navigations = entityType.GetNavigations().Select(n=> n.Name).ToList();
            var query = Table.AsQueryable().Where(predicate);
            foreach(var navigationProperty in navigations)
            {
                query = query.Include(navigationProperty);
            };
            return query;
        }
        
        private async Task<bool> Save()
        {
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
