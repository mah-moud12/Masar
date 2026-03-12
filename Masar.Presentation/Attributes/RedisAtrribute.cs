using Masar.Domain.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Presentation.Attributes
{
    internal class RedisAtrribute : ActionFilterAttribute
    {
        private readonly int _timeToLive;

        public RedisAtrribute(int timeToLive = 10)
        {
            _timeToLive = timeToLive;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var _cacheRepo = context.HttpContext.RequestServices.GetRequiredService<ICacheServices>();
            var CreateKey = (HttpContext context1) =>
            {
                var Key = new StringBuilder();
                Key.Append(context1.Request.Path); // https://localhost:7237/api/User
                foreach (var item in context1.Request.Query.OrderBy(x => x.Key))
                {
                    Key.Append($"|{item.Key}={item.Value}");
                }
                return Key.ToString();
            };


            var cacheKey = CreateKey(context.HttpContext);

            var cacheValue = await _cacheRepo.GetCacheAsync(cacheKey);
            if (cacheValue is not null)
            {
                context.Result = new ContentResult
                {
                    Content = cacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            var valueReturned = await next.Invoke();
            if (valueReturned.Result is OkObjectResult res)
            {
                await _cacheRepo.SetCacheAsync(cacheKey,res.Value!, TimeSpan.FromMinutes(_timeToLive));
            }
        }
    }
}
