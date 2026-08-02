using Masar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface IUnitOfWork
    {

        public IGenericRepository<TEntity,TKey> GetGenericRepository<TEntity,TKey>() where TEntity : BaseEntity<TKey>,new();
        public INotificationRepository NotificationRepository { get; }
        public ILiveSharedRepository LiveSharedRepository { get; }
        Task<int> SaveChangesAsync();
    }
}
