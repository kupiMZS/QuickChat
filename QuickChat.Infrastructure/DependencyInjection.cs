using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuickChat.Core.Interfaces;
using QuickChat.Infrastructure.Data;
using QuickChat.Infrastructure.Services;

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
                    b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));
            
            return services;
        }

        public static IServiceCollection AddAiServices(this IServiceCollection services)
        {
            services.AddHttpClient<IAiService, OllamaAiService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            services.AddScoped<IAiService, OllamaAiService>();

            return services;
        }

        public static IServiceCollection AddCacheServices(this IServiceCollection services)
        {
            services.AddScoped<ICacheService, RedisCacheService>();
            services.AddScoped<IMessageService, CachedMessageService>();
            return services;
        }

        public static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("RedisConnection");
                options.InstanceName = "QuickChat_";
            });

            return services;
        }
    }
}