using Masar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface IGenericRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>, new ()
    {
        public Task<IEnumerable<TEntity>> GetAllAsync(Func<TEntity, bool>? func = null);
        public Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification);
        public Task<TEntity?> GetByIdAsync(TKey id);
        public Task<TEntity?> GetByIdAsync(ISpecification<TEntity,TKey> spec);
        public Task  AddAsync(TEntity entity);
        public void Delete(TEntity entity);
        public void Update(TEntity entity);
    }
}
