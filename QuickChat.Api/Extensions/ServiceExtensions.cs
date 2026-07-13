using QuickChat.Api.Middleware;

namespace QuickChat.Api.Extensions;

public static class ServiceExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}
