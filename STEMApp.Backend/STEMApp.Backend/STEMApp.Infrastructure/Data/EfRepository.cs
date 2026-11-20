using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;

namespace STEMApp.Infrastructure.Data
{
    public class EfRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly STEMAppDbContext _dbContext;
        private readonly DbSet<T> _entities;

        public EfRepository(STEMAppDbContext dbContext)
        {
            _dbContext = dbContext;
            _entities = dbContext.Set<T>();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            var entity = await _entities.FindAsync(id);
            return entity == null || entity.IsDeleted ? null : entity;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _entities.Where(entity => !entity.IsDeleted).ToListAsync();
        }

        public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _entities.Where(entity => !entity.IsDeleted).Where(predicate).ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            if (entity.Id == Guid.Empty)
                entity.Id = Guid.NewGuid();

            entity.CreatedAt = DateTime.UtcNow;
            await _entities.AddAsync(entity);
            return entity;
        }

        public Task UpdateAsync(T entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            _entities.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            _entities.Update(entity);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            return _entities.AnyAsync(entity => entity.Id == id && !entity.IsDeleted);
        }

        public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            var query = _entities.Where(entity => !entity.IsDeleted);
            if (predicate != null)
                query = query.Where(predicate);

            return query.CountAsync();
        }
    }
}
