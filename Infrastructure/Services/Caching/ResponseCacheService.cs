using Application.Abstractions.Services;
using StackExchange.Redis;
using System.Text.Json;

namespace Infrastructure.Services.Caching
{
    public class ResponseCacheService : IResponseCacheService
    {
        private readonly IDatabase _database;
        public ResponseCacheService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        
        public async Task<string?> GetCachedResponse(string key)
        {
            var response = await _database.StringGetAsync(key);
            if (response.IsNullOrEmpty) return null;
            return response;
        }

        public async Task CacheResponseAsync(string key, object response, TimeSpan expiration)
        {
            if (response is null) return;
            var options = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
            var serializedResponse = JsonSerializer.Serialize(response, options);
            await _database.StringSetAsync(key, serializedResponse, expiration);
        }
    }
}
