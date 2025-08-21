using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Utility.Middlewares
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<RateLimitingMiddleware> _logger;
        private readonly ConcurrentDictionary<string, (int Count, DateTime WindowStart)> _requestCounts;
        private readonly int _requestLimit;
        private readonly TimeSpan _windowSize;

        public RateLimitingMiddleware(
            RequestDelegate next,
            IConfiguration configuration,
            ILogger<RateLimitingMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
            _requestCounts = new ConcurrentDictionary<string, (int, DateTime)>();
            _requestLimit = _configuration.GetSection("RateLimiting:RequestLimit").Get<int>();
            _windowSize = TimeSpan.FromSeconds(_configuration.GetSection("RateLimiting:WindowSizeSeconds").Get<int>());
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Get client identifier (UserID for authenticated, IP for unauthenticated)
            string clientId = GetClientIdentifier(context);
            if (string.IsNullOrEmpty(clientId))
            {
                _logger.LogWarning("Could not identify client for rate limiting");
                await _next(context);
                return;
            }

            // Get or initialize request count
            var now = DateTime.UtcNow;
            var (count, windowStart) = _requestCounts.GetOrAdd(clientId, (0, now));

            // Check if window has expired
            if (now - windowStart > _windowSize)
            {
                _requestCounts[clientId] = (1, now);
            }
            else
            {
                // Increment count and check limit
                count = _requestCounts.AddOrUpdate(clientId, (1, windowStart), (key, old) => (old.Count + 1, old.WindowStart)).Count;

                if (count > _requestLimit)
                {
                    // Return 429 Too Many Requests
                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.Response.Headers["Retry-After"] = ((int)_windowSize.TotalSeconds).ToString();
                    var errorResponse = new
                    {
                        Errors = new[] { $"Rate limit exceeded. Try again in {_windowSize.TotalSeconds} seconds." }
                    };
                    var json = JsonSerializer.Serialize(errorResponse);
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(json);
                    _logger.LogInformation("Rate limit exceeded for client {ClientId}. Current count: {Count}", clientId, count);
                    return;
                }
            }

            // Proceed to next middleware
            await _next(context);
        }

        private string GetClientIdentifier(HttpContext context)
        {
            // Prefer UserID from JWT for authenticated users
            if (context.User.Identity.IsAuthenticated)
            {
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    return $"user:{userId}";
                }
            }

            // Fallback to IP address for unauthenticated users
            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            return string.IsNullOrEmpty(ipAddress) ? null : $"ip:{ipAddress}";
        }
    }

    public static class RateLimitingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RateLimitingMiddleware>();
        }
    }
}