using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;

namespace STEMApp.Infrastructure.Data
{
    public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly ConcurrentDictionary<Guid, T> _store = new();

        public Task<T?> GetByIdAsync(Guid id)
        {
            _store.TryGetValue(id, out var entity);
            if (entity != null && entity.IsDeleted) return Task.FromResult<T?>(null);
            return Task.FromResult(entity);
        }

        public Task<IReadOnlyList<T>> GetAllAsync()
        {
            var list = _store.Values.Where(e => !e.IsDeleted).ToList();
            return Task.FromResult((IReadOnlyList<T>)list);
        }

        public Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            var compiled = predicate.Compile();
            var list = _store.Values.Where(e => !e.IsDeleted && compiled(e)).ToList();
            return Task.FromResult((IReadOnlyList<T>)list);
        }

        public Task<T> AddAsync(T entity)
        {
            entity.Id = entity.Id == Guid.Empty ? Guid.NewGuid() : entity.Id;
            entity.CreatedAt = DateTime.UtcNow;
            _store[entity.Id] = entity;
            return Task.FromResult(entity);
        }

        public Task UpdateAsync(T entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            _store[entity.Id] = entity;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            _store[entity.Id] = entity;
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            return Task.FromResult(_store.TryGetValue(id, out var e) && !e.IsDeleted);
        }

        public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            var query = _store.Values.Where(e => !e.IsDeleted);
            if (predicate != null)
            {
                var compiled = predicate.Compile();
                query = query.Where(compiled);
            }
            return Task.FromResult(query.Count());
        }
    }
}
