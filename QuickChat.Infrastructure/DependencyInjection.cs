using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuickChat.Core.Interfaces;
using QuickChat.Infrastructure.Data;
using QuickChat.Infrastructure.Services;
using StackExchange.Redis;

namespace QuickChat.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b =>
                    {
                        b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                        b.EnableRetryOnFailure(
                            maxRetryCount: 12,
                            maxRetryDelay: TimeSpan.FromSeconds(15),
                            errorNumbersToAdd: new[] { 40613 });
                    }));

            return services;
        }

        public static IServiceCollection AddAiServices(this IServiceCollection services)
        {
            services.AddHttpClient<IAiService, OllamaAiService>((serviceProvider, client) =>
            {
                var configuration = serviceProvider.GetRequiredService<IConfiguration>();
                var baseUrl = configuration["AiSettings:BaseUrl"] ?? "http://localhost:11434";
                client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            return services;
        }

        public static IServiceCollection AddCacheServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var provider = configuration["CacheSettings:Provider"] ?? "Memory";

            if (provider.Equals("Redis", StringComparison.OrdinalIgnoreCase))
            {
                services.AddRedisCache(configuration);
                services.AddScoped<ICacheService, RedisCacheService>();
            }
            else
            {
                services.AddMemoryCache();
                services.AddSingleton<ICacheService, MemoryCacheService>();
            }

            services.AddScoped<IMessageService, CachedMessageService>();
            return services;
        }

        public static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("RedisConnection")
                ?? throw new InvalidOperationException("Redis connection string is not configured.");
            var instanceName = configuration["CacheSettings:InstanceName"] ?? "QuickChat_";

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = connectionString;
                options.InstanceName = instanceName;
            });

            services.AddSingleton<IConnectionMultiplexer>(_ =>
            {
                var options = ConfigurationOptions.Parse(connectionString);
                options.AbortOnConnectFail = false;
                return ConnectionMultiplexer.Connect(options);
            });

            return services;
        }
    }
}
