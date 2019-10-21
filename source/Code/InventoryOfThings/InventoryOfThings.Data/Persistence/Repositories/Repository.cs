using InventoryOfThings.Data.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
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

        public void AddRange(IEnumerable<TEntity> entities) => this.Context.Set<TEntity>().AddRange(entities);

        public void Attach(TEntity entity) => this.Context.Set<TEntity>().Attach(entity);

        public void Edit(TEntity entity) => this.Context.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

        public TEntity FindOne(Expression<Func<TEntity, bool>> predicate)
        {
            return (TEntity)Context.Set<TEntity>().Where(predicate).FirstOrDefault();
        }

        public async Task<TEntity> Get(Guid id) => await this.Context.Set<TEntity>().FindAsync(id);

        public async Task<IEnumerable<TEntity>> GetAll() => await this.Context.Set<TEntity>().ToListAsync();

        public bool HasChanges() => this.Context.ChangeTracker.HasChanges();

        public void Remove(TEntity entity) => this.Context.Set<TEntity>().Remove(entity);

        public void RemoveRange(IEnumerable<TEntity> entities) => this.Context.Set<TEntity>().RemoveRange(entities);

        public async Task<int> GetCount() => await this.Context.Set<TEntity>().CountAsync();
    }
}
