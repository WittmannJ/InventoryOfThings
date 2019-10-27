using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Core.Repositories
{
    public interface IRepository<TEntity> where TEntity : class
    {
        TEntity Get(Guid id);

        Task<TEntity> GetAsync(Guid id);

        IEnumerable<TEntity> GetAll();

        Task<IEnumerable<TEntity>> GetAllAsync();

        Task<TEntity> FindOneAsync(Expression<Func<TEntity, bool>> predicate);

        void Add(TEntity entity);

        void AddAsync(TEntity entity);

        void AddRange(IEnumerable<TEntity> entities);

        void AddRangeAsync(IEnumerable<TEntity> entities);

        void Remove(TEntity entity);

        void RemoveRange(IEnumerable<TEntity> entities);

        void Edit(TEntity entity);

        void Attach(TEntity entity);

        bool HasChanges();

        Task<int> GetCountAsync();
    }
}
