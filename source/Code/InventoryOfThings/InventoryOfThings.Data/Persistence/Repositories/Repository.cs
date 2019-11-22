using InventoryOfThings.Data.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected Repository(InventoryOfThingsContext context)
        {
            this.Context = context;
        }

        protected InventoryOfThingsContext Context { get; set; }

        public void Add(TEntity entity) => this.Context.Set<TEntity>().Add(entity);

        public async void AddAsync(TEntity entity) => await this.Context.Set<TEntity>().AddAsync(entity);

        public void AddRange(IEnumerable<TEntity> entities) => this.Context.Set<TEntity>().AddRange(entities);

        public async void AddRangeAsync(IEnumerable<TEntity> entities) => await this.Context.Set<TEntity>().AddRangeAsync(entities);

        public void Attach(TEntity entity) => this.Context.Set<TEntity>().Attach(entity);

        public void Edit(TEntity entity) => this.Context.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

        public async Task<TEntity> FindOneAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await Context.Set<TEntity>().Where(predicate).FirstOrDefaultAsync();
        }

        public TEntity Get(Guid id) => this.Context.Set<TEntity>().Find(id);

        public async Task<TEntity> GetAsync(Guid id) => await this.Context.Set<TEntity>().FindAsync(id);

        public IEnumerable<TEntity> GetAll() => this.Context.Set<TEntity>().ToList();

        public async Task<IEnumerable<TEntity>> GetAllAsync() => await this.Context.Set<TEntity>().ToListAsync();

        public bool HasChanges() => this.Context.ChangeTracker.HasChanges();

        public void Remove(TEntity entity) => this.Context.Set<TEntity>().Remove(entity);

        public void RemoveRange(IEnumerable<TEntity> entities) => this.Context.Set<TEntity>().RemoveRange(entities);

        public async Task<int> GetCountAsync() => await this.Context.Set<TEntity>().CountAsync();        
    }
}
