using InventoryOfThings.Data.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected Repository(InventoryOfThingsContext context)
        {
            this.Context = context;
        }

        protected InventoryOfThingsContext Context { get; set; }


        //TODO: Implement given functions from the interface
        //TODO: Test this functions. I have used "this.Context.Set<TEntity>.Add(entity);
        public void Add(TEntity entity) => this.Context.Set<TEntity>().Add(entity);

        public void AddRange(IEnumerable<TEntity> entities)
        {
            this.Context.AddRange(entities);
        }

        public void Attach(TEntity entity)
        {
            throw new NotImplementedException();
        }

        public void Edit(TEntity entity)
        {
            throw new NotImplementedException();
        }

        public TEntity FindOne(Expression<Func<TEntity, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public TEntity Get(Guid id) => this.Context.Set<TEntity>().Find(id);

        public IEnumerable<TEntity> GetAll() => this.Context.Set<TEntity>().ToList();

        public bool HasChanges()
        {
            throw new NotImplementedException();
        }

        public void Remove(TEntity entity)
        {
            throw new NotImplementedException();
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            throw new NotImplementedException();
        }
    }
}
