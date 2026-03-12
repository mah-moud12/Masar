using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface ICacheServices
    {
        public Task<string?> GetCacheAsync(string cacheKey);
        public Task<bool> SetCacheAsync(string cacheKey, object value, TimeSpan timeToLive);
    }
}
