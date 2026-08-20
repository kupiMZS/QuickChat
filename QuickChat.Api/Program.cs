using System.Text;
using System.Threading.RateLimiting;
using HealthChecks.Redis;
using HealthChecks.Uris;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using QuickChat.Api.Hubs;
using QuickChat.Api.Middleware;
using QuickChat.Core.Entities;
using QuickChat.Infrastructure;
using QuickChat.Infrastructure.Data;
using Scalar.AspNetCore;
using Serilog;

// ========== CONFIGURE SERILOG ==========
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("OpenTelemetry", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/quickchat-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}"
    )
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Use Serilog
builder.Host.UseSerilog();

// ========== ADD SERVICES ==========

// 1. Add Controllers
builder.Services.AddControllers();

// 2. Add OpenAPI
builder.Services.AddOpenApi();

// 3. Add Infrastructure (database)
builder.Services.AddInfrastructure(builder.Configuration);

// 4. Add AI Services
builder.Services.AddAiServices();

// 5. Add the configured cache provider and message caching service.
// Memory is suitable for a single-instance demo; Redis remains available for scaled deployments.
builder.Services.AddCacheServices(builder.Configuration);

// 6. Add memory cache as fallback
builder.Services.AddMemoryCache();

// 7. Add Identity (user management)
builder
    .Services.AddIdentity<User, Role>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 8. Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var jwtSecret = jwtSettings["SecretKey"];

// WebApplicationFactory applies ConfigureWebHost customizations after this
// top-level startup code runs. Use a fixed, non-production key only for the
// isolated Test environment so integration tests can construct the host.
if (string.IsNullOrWhiteSpace(jwtSecret) && builder.Environment.IsEnvironment("Test"))
{
    jwtSecret = "QuickChatIntegrationTestsOnlySigningKey2026";
    builder.Configuration["JwtSettings:SecretKey"] = jwtSecret;
}

if (string.IsNullOrWhiteSpace(jwtSecret))
{
    throw new InvalidOperationException(
        "JWT SecretKey is not configured. Use .NET User Secrets for local development or a managed secret store in deployed environments."
    );
}

var secretKey = Encoding.ASCII.GetBytes(jwtSecret);

builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(secretKey),
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chathub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            },
        };
    });

// 9. Add SignalR
builder.Services.AddSignalR();

// 10. Add Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    // Global rate limit: 100 requests per minute per IP
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100,
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1),
            }
        )
    );

    // AI endpoint: 10 requests per minute
    options.AddPolicy(
        "AiRateLimit",
        httpContext =>
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                factory: partition => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = 10,
                    QueueLimit = 0,
                    Window = TimeSpan.FromMinutes(1),
                }
            );
        }
    );

    // Chat endpoint: 60 messages per minute
    options.AddPolicy(
        "ChatRateLimit",
        httpContext =>
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                factory: partition => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = 60,
                    QueueLimit = 0,
                    Window = TimeSpan.FromMinutes(1),
                }
            );
        }
    );

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.");
    };
});

// 11. Add CORS with Environment-Specific Policies
builder.Services.AddCors(options =>
{
    // Development policy - permissive for local testing
    options.AddPolicy(
        "Development",
        corsBuilder =>
        {
            corsBuilder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
        }
    );

    // Production policy - strict for security
    options.AddPolicy(
        "Production",
        corsBuilder =>
        {
            corsBuilder
                .WithOrigins(
                    "https://yourdomain.com",
                    "https://www.yourdomain.com",
                    "https://quickchat.yourdomain.com",
                    "https://your-app-name.azurewebsites.net",
                    "https://localhost:7092",
                    "https://localhost:5009",
                    "http://localhost:5009"
                )
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        }
    );

    // Staging policy - for pre-production testing
    options.AddPolicy(
        "Staging",
        corsBuilder =>
        {
            corsBuilder
                .WithOrigins(
                    "https://staging.yourdomain.com",
                    "https://your-app-name-staging.azurewebsites.net"
                )
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        }
    );
});

// ========== 12. ADD OPEN TELEMETRY ==========
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(options =>
        {
            options.Filter = (context) =>
                !context.Request.Path.StartsWithSegments("/health") &&
                !context.Request.Path.StartsWithSegments("/health/live") &&
                !context.Request.Path.StartsWithSegments("/health/ready");
        })
        .AddHttpClientInstrumentation()
        .AddSqlClientInstrumentation()
        .AddSource("QuickChat.*")
    // .AddConsoleExporter()  // ← REMOVED - stops console spam
    // Uncomment for OTLP endpoint (Grafana Tempo, Jaeger)
    // .AddOtlpExporter(options =>
    // {
    //     options.Endpoint = new Uri("http://localhost:4317");
    // })
    )
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
    // .AddRuntimeInstrumentation()  // ← REMOVED - too noisy
    // .AddConsoleExporter()        // ← REMOVED - stops console spam
    // Uncomment for Prometheus
    // .AddPrometheusExporter()
    // Uncomment for OTLP
    // .AddOtlpExporter()
    );

// ========== 13. ADD HEALTH CHECKS ==========
var ollamaBaseUrl = builder.Configuration["AiSettings:BaseUrl"] ?? "http://localhost:11434";
var aiEnabled = builder.Configuration.GetValue("AiSettings:Enabled", false);

var healthChecks = builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>(
        name: "SQL Server",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
        tags: new[] { "database", "ready" });

if ((builder.Configuration["CacheSettings:Provider"] ?? "Memory")
    .Equals("Redis", StringComparison.OrdinalIgnoreCase))
{
    healthChecks.AddRedis(
        builder.Configuration.GetConnectionString("RedisConnection") ?? "localhost:6379",
        name: "Redis",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
        tags: new[] { "cache", "ready" });
}

if (aiEnabled)
{
    healthChecks.AddUrlGroup(
        new Uri($"{ollamaBaseUrl.TrimEnd('/')}/api/tags"),
        name: "Ollama",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
        tags: new[] { "ai", "ready" });
}

// ========== BUILD THE APP ==========

var app = builder.Build();

// ========== CONFIGURE MIDDLEWARE ==========

// 1. Rate Limiting (MUST be before routing)
app.UseRateLimiter();

// 2. Correlation ID Middleware (MUST be early in pipeline)
app.UseMiddleware<CorrelationIdMiddleware>();

// 3. OpenAPI and Scalar UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
}

// 4. HTTPS redirection. The default Development profile is HTTP-only, so
// redirect only outside Development and tests.
if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Test"))
{
    app.UseHttpsRedirection();
}

// 5. Serve static files
app.UseStaticFiles();

// 6. CORS - Use environment-specific policy
if (app.Environment.IsDevelopment())
{
    app.UseCors("Development");
}
else if (app.Environment.IsStaging())
{
    app.UseCors("Staging");
}
else
{
    app.UseCors("Production");
}

// 7. Authentication
app.UseAuthentication();

// 8. Authorization
app.UseAuthorization();

// 9. Map controllers
app.MapControllers();

// 10. Map SignalR Hub
app.MapHub<ChatHub>("/chathub");

// 11. Health Checks
app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => true
});

app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => true,
    AllowCachingResponses = false
});

// 12. Create database and seed data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var strategy = dbContext.Database.CreateExecutionStrategy();
    await strategy.ExecuteAsync(() => dbContext.Database.MigrateAsync());
}

app.Run();

// Make the Program class accessible to tests
public partial class Program { }
