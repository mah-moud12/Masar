using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface ICacheRepository
    {
        public Task<string?> GetAsync(string cacheKey);
        public Task<bool> SetAsync(string cacheKey,string value,TimeSpan timeToLive);
    }
}
