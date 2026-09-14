using CustomTaskFlow.Api.Common;
using CustomTaskFlow.Api.DTOs;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;

namespace CustomTaskFlow.Api.Caching
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _cacheLocks = new();

        public MemoryCacheService(IMemoryCache memoryCache) 
        {
            _memoryCache = memoryCache;
        }

        public  T? Get<T>(string key)
        {
            if (_memoryCache.TryGetValue(key, out T? value ))
            {
                return value;
            }
            return default;
        }

        public void Set<T>(string key, T value, MemoryCacheEntryOptions options)
        {
            _memoryCache.Set(key, value, options);
        }

        public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, MemoryCacheEntryOptions options)
        {
            if (_memoryCache.TryGetValue(key, out T? value))
            {
                return  value!;        
            }
            var semaphore = GetSemaphore(key);
            await semaphore.WaitAsync();
            try
            {
                if (_memoryCache.TryGetValue(key, out T? value2))
                {
                    return value2!;
                }
                var result = await factory();
                _memoryCache.Set(key, result, options);
                return result;
            }
            finally
            {
                semaphore.Release();
            }
        }

        public void Remove(string key)
        {
           _memoryCache.Remove(key);
        }
   
        private SemaphoreSlim GetSemaphore(string cacheKey)
        {
            return _cacheLocks.GetOrAdd(
                cacheKey,
                _ => new SemaphoreSlim(1, 1)
            );
        }
    }
}
