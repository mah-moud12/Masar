using Masar.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.ExceptionHandler
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate next;
        private readonly ILogger logger;

        public GlobalExceptionHandler(RequestDelegate next,ILogger<GlobalExceptionHandler> logger)
        {
            this.next = next;
            this.logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next.Invoke(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    var problem = new ProblemDetails()
                    {
                        Title = "Not Found EndPoint",
                        Detail = $"The requested resource was not found.",
                        Instance = context.Request.Path,
                        Status = StatusCodes.Status404NotFound
                    };
                    await context.Response.WriteAsJsonAsync(problem);
                }
            }
            catch (Exception ex)
            {
                // logging the exception
                logger.LogError($"An error occurred while processing the request: {ex.Message}");
                // write response to client
                // set status code
                var problem = new ProblemDetails()
                {
                    Title = $"Error of {ex.Message}",
                    Detail = $"An error occurred while processing the request: {ex.Message}",
                    Instance = context.Request.Path,
                    Status = ex switch
                    {
                         NotFoundException =>  StatusCodes.Status404NotFound,
                         InvalidOperationExceptionn => StatusCodes.Status400BadRequest,
                        _ => StatusCodes.Status500InternalServerError
                    }
                };
                context.Response.StatusCode = problem.Status.Value;
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
    }
}
