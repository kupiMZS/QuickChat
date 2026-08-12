using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickChat.Infrastructure.Data;

namespace QuickChat.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private static readonly object _lock = new object();
    private static bool _databaseInitialized = false;
    
    private const string TestConnectionString = "Server=localhost;Database=QuickChatTestDb_Integration;User Id=sa;Password=MyDev@2026;Trusted_Connection=false;Encrypt=false;TrustServerCertificate=true;";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");

        builder.ConfigureServices(services =>
        {
            // Remove the real DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add SQL Server for testing
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(TestConnectionString);
            });

            // Ensure database is created only once
            lock (_lock)
            {
                if (!_databaseInitialized)
                {
                    var sp = services.BuildServiceProvider();
                    using var scope = sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();
                    _databaseInitialized = true;
                }
            }
        });
    }
}
