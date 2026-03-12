using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Persistence.Data.DbContexts;
using Masar.Services_Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence.Repostories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MasarDbContext _dbContext;
        public INotificationRepository GetNotificationRepository { get; }
        private readonly Dictionary<Type, object> repositories = [];

        public UnitOfWork(MasarDbContext dbContext,INotificationRepository notificationRepository)
        {
            _dbContext = dbContext;
            GetNotificationRepository = notificationRepository;
        }


        public IGenericRepository<TEntity, TKey> GetGenericRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>, new()
        {
            var entityType = typeof(TEntity);
            if (repositories.TryGetValue(entityType, out object? repo))
                return (IGenericRepository<TEntity,TKey>)repo;

            var newRepo = new GenericRepository<TEntity, TKey>(_dbContext);
            repositories[entityType] = newRepo;
            return newRepo;
        }

        public async Task<int> SaveChangesAsync()
            => await _dbContext.SaveChangesAsync();
    }
}
