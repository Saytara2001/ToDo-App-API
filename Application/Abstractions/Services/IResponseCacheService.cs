namespace Application.Abstractions.Services
{
    public interface IResponseCacheService
    {
        Task CacheResponseAsync(string key, object response, TimeSpan expiration);
        Task<string?> GetCachedResponse(string key);
    }
}
