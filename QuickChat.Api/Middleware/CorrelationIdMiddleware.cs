using Serilog.Context;

namespace QuickChat.Api.Middleware;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check if correlation ID exists in request header
        if (!context.Request.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
        {
            // Generate new correlation ID
            correlationId = Guid.NewGuid().ToString();
        }

        // Add to response headers
        context.Response.Headers.Append("X-Correlation-ID", correlationId);

        // Add to log context
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            _logger.LogInformation("Request started: {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            try
            {
                await _next(context);
            }
            finally
            {
                _logger.LogInformation("Request completed: {Method} {Path} - {StatusCode}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode);
            }
        }
    }
}