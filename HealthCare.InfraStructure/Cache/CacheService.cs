using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using HealthCare.Application.Abstraction.Cache;
using Microsoft.Extensions.Caching.Distributed;


namespace HealthCare.InfraStructure.Cache
{
    public class CacheService(IDistributedCache cache) : ICacheService
    {
        public  async Task<T> GetAsync<T>(string key)
        {
            var data = await cache.GetStringAsync(key);

            if (string.IsNullOrEmpty(data))
                return default;

            return JsonSerializer.Deserialize<T>(data)!;
        }

        public async Task RemoveAsync(string key)
        {
            await cache.RemoveAsync(key);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan expiry)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiry
            };

            var json = JsonSerializer.Serialize(value);

            await cache.SetStringAsync(key, json, options);
        }
    }
}
