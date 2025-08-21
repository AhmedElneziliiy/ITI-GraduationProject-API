using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Utility.Middlewares
{
    // ErrorHandlingMiddleware
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;
        private readonly IConfiguration _configuration;

        public ErrorHandlingMiddleware(
            RequestDelegate next,
            ILogger<ErrorHandlingMiddleware> logger,
            IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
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

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            string errorMessage;
            HttpStatusCode statusCode;

            switch (exception)
            {
                case ArgumentException argEx:
                    statusCode = HttpStatusCode.BadRequest;
                    errorMessage = argEx.Message;
                    _logger.LogWarning(exception, "Bad request in {Path}: {Message}", context.Request.Path, argEx.Message);
                    break;
                case UnauthorizedAccessException authEx:
                    statusCode = HttpStatusCode.Unauthorized;
                    errorMessage = authEx.Message;
                    _logger.LogWarning(exception, "Unauthorized access in {Path}: {Message}", context.Request.Path, authEx.Message);
                    break;
                case KeyNotFoundException notFoundEx:
                    statusCode = HttpStatusCode.NotFound;
                    errorMessage = notFoundEx.Message;
                    _logger.LogWarning(exception, "Resource not found in {Path}: {Message}", context.Request.Path, notFoundEx.Message);
                    break;
                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    errorMessage = _configuration.GetSection("ErrorHandling:DefaultErrorMessage").Get<string>() ?? "An unexpected error occurred.";
                    _logger.LogError(exception, "Unhandled exception in {Path}: {Message}", context.Request.Path, exception.Message);
                    break;
            }

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var errorResponse = new
            {
                Errors = new[] { errorMessage }
            };

            var json = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(json);
        }
    }

    public static class ErrorHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}