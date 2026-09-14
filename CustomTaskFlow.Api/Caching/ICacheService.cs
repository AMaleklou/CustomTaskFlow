using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace CustomTaskFlow.Api.Caching
{
    public interface ICacheService
    {
        T? Get<T>(string key);
        void Set<T>(
            string key,
            T value,
            MemoryCacheEntryOptions options);
        Task<T> GetOrCreateAsync<T>(
        string key,
        Func<Task<T>> factory,
        MemoryCacheEntryOptions options);

        void Remove(string key);
    }
}
