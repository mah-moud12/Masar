using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence.Repostories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>, new()
    {
        private readonly MasarDbContext _dbContext;

        public GenericRepository(MasarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(TEntity entity) 
            => await _dbContext.Set<TEntity>().AddAsync(entity);
        public void Delete(TEntity entity) 
            => _dbContext.Set<TEntity>().Remove(entity);
        public async Task<IEnumerable<TEntity>> GetAllAsync(Func<TEntity,bool>? func = null)
        {
            if(func is null)
                return await _dbContext.Set<TEntity>().ToListAsync();
            else 
                return _dbContext.Set<TEntity>().Where(func).ToList();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
        {
            return await EvaluatorSpecification.CreateQuery<TEntity, TKey>(specification,_dbContext.Set<TEntity>()).ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TKey id)
            => await _dbContext.Set<TEntity>().FindAsync(id);

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> spec)
        {
            return await EvaluatorSpecification.CreateQuery<TEntity, TKey>(spec, _dbContext.Set<TEntity>()).FirstOrDefaultAsync();
        }

        public void Update(TEntity entity)
            =>_dbContext.Set<TEntity>().Update(entity);
    }
}
