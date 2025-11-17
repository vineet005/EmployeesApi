using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EmployeesApi.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            object payload;
            int statusCode;

            // Handle EF Core update exceptions (unique constraint / duplicates)
            if (exception is DbUpdateException dbEx)
            {
                // Try to detect SQL unique constraint violations
                var inner = dbEx.InnerException?.Message ?? string.Empty;
                if (inner.Contains("Cannot insert duplicate key", StringComparison.OrdinalIgnoreCase)
                 || inner.Contains("duplicate key", StringComparison.OrdinalIgnoreCase)
                 || inner.Contains("Violation of UNIQUE KEY", StringComparison.OrdinalIgnoreCase)
                 || inner.Contains("Cannot insert duplicate", StringComparison.OrdinalIgnoreCase))
                {
                    statusCode = (int)HttpStatusCode.Conflict;
                    payload = new { error = "Conflict: duplicate value (unique constraint violated)" };
                    _logger.LogWarning(dbEx, "Unique constraint violation: {Message}", inner);
                }
                else
                {
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    payload = new { error = "Database update error" };
                    _logger.LogError(dbEx, "Database update exception");
                }
            }
            // Handle bad request due to malformed JSON / bad HTTP request
            else if (exception is BadHttpRequestException badReqEx)
            {
                statusCode = (int)HttpStatusCode.BadRequest;
                payload = new { error = $"Bad request: {badReqEx.Message}" };
                _logger.LogWarning(badReqEx, "Bad request");
            }
            else
            {
                // generic server error
                statusCode = (int)HttpStatusCode.InternalServerError;
                payload = new { error = "An unexpected server error occurred" };
                _logger.LogError(exception, "Unhandled exception");
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(payload, options));
        }
    }

    // convenience extension
    public static class ErrorHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiErrorHandling(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}
