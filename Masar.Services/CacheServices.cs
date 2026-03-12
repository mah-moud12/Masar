using Masar.Domain.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Masar.Services
{
    public class CacheServices : ICacheServices
    {
        private readonly ICacheRepository _cacheRepo;

        public CacheServices(ICacheRepository cacheRepository)
        {
            _cacheRepo = cacheRepository;
        }
        public async Task<string?> GetCacheAsync(string cacheKey)
                    => await _cacheRepo.GetAsync(cacheKey);

        public async Task<bool> SetCacheAsync(string cacheKey, object value, TimeSpan timeToLive)
        {
            var valueAsString = JsonSerializer.Serialize(value,new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            return await _cacheRepo.SetAsync(cacheKey, valueAsString, timeToLive);
        }
    }
}
