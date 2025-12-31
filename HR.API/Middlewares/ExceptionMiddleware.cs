using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using Microsoft.AspNetCore.Diagnostics;

namespace HR.API.Middlewares
{
    public class ExceptionMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next,ILogger<ExceptionMiddleware> logger )
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IExceptionRepository exceptionRepository)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "An unhandled exception occurred.");
                var exceptionContext = context.Features.Get<IExceptionHandlerPathFeature>();
                var log = new AppException()
                {
                    Type = "Error",
                    Message = exception.Message,
                    StackTrace = exception.StackTrace ?? "",
                    UserId = context.User.GetUserId(),
                    Url = exceptionContext?.Path ?? "",
                    InnerException = exception.InnerException?.Message ?? "",
                    CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                };
                await exceptionRepository.AddAsync(log);
                // Modify the response as needed.
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("An error occurred while processing your request.");
            }

        }

    }
}
