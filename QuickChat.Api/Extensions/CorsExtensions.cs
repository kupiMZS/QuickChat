
namespace QuickChat.Api.Extensions;

public static class CorsExtensions
{
    public static IServiceCollection AddCustomCors(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var corsSettings = configuration.GetSection("CorsSettings");
        var allowedOrigins = corsSettings.GetSection("AllowedOrigins").Get<string[]>()
            ?? new[] { "https://localhost:5009", "https://localhost:7092" };

        services.AddCors(options =>
        {
            // Development policy - allows everything
            options.AddPolicy("Development",
                corsBuilder =>
                {
                    corsBuilder.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });

            // Production policy - strict
            options.AddPolicy("Production",
                corsBuilder =>
                {
                    corsBuilder.WithOrigins(allowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });

            // Allow SignalR-specific headers
            options.AddPolicy("SignalR",
                corsBuilder =>
                {
                    corsBuilder.WithOrigins(allowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials()
                        .WithExposedHeaders("x-request-id");
                });
        });

        return services;
    }
}