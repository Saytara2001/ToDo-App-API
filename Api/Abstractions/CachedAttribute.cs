using Application.Abstractions.Services;
using Domain.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace Api.Abstractions
{
    public class CachedAttribute : Attribute, IAsyncActionFilter
    {
        private readonly int _expirationTime;

        public CachedAttribute(int expirationTime)
        {
            _expirationTime = expirationTime;
        }
        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {

            var cacheService = context.HttpContext.RequestServices
                .GetRequiredService<IResponseCacheService>();

            var cacheKey = GenerateCacheKeyFromRequest(context.HttpContext.Request);
            var cachedResponse = await cacheService.GetCachedResponse(cacheKey);
            if (!string.IsNullOrEmpty(cachedResponse))
            {
                var contentResult = new ContentResult()
                {
                    Content = cachedResponse,
                    ContentType = "application/json"
                };
                context.Result = contentResult;
                return;
            }

            var excutedEndPointContext = await next.Invoke();
            if (excutedEndPointContext.Result is OkObjectResult result)
            {
                await cacheService.CacheResponseAsync(
                    cacheKey,
                    result,
                    TimeSpan.FromSeconds(_expirationTime)
                    );
            }
        }

        private string GenerateCacheKeyFromRequest(HttpRequest request)
        {
            var keyBuilder = new StringBuilder();
            keyBuilder.Append(request.Path); // api/todoItems
            foreach (var (key, value) in request.Query.OrderBy(x => x.Key))
            {
                keyBuilder.Append($"|{key}-{value}");
                // api/todoItems|sort-name|pageSize-5|page-2
            }
            return keyBuilder.ToString();
        }
    }
}
