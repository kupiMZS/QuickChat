using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuickChat.Api.Hubs;
using QuickChat.Core.Entities;
using QuickChat.Infrastructure;
using QuickChat.Infrastructure.Data;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ========== ADD SERVICES ==========

// 1. Add Controllers
builder.Services.AddControllers();

// 2. Add OpenAPI
builder.Services.AddOpenApi();

// 3. Add Infrastructure (database)
builder.Services.AddInfrastructure(builder.Configuration);

// 4. Add AI Services
builder.Services.AddAiServices();

// 5. Add Redis Caching
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
    options.InstanceName = "QuickChat_";
});

// 5.5 Add Cache Services (ICacheService, IMessageService)
builder.Services.AddCacheServices();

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
var secretKey = Encoding.ASCII.GetBytes(
    jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured")
);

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
                    "https://yourdomain.com", // Your production domain
                    "https://www.yourdomain.com", // www subdomain
                    "https://quickchat.yourdomain.com", // Subdomain
                    "https://your-app-name.azurewebsites.net", // Azure default URL
                    "https://localhost:7092", // For local HTTPS testing
                    "https://localhost:5009", // For local HTTP testing
                    "http://localhost:5009" // For local HTTP testing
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

// ========== BUILD THE APP ==========

var app = builder.Build();

// ========== CONFIGURE MIDDLEWARE ==========

// 1. Rate Limiting (MUST be before routing)
app.UseRateLimiter();

// 2. OpenAPI and Scalar UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
}

// 3. HTTPS redirection (skip in test environment)
if (!app.Environment.IsEnvironment("Test"))
{
    app.UseHttpsRedirection();
}

// 4. Serve static files
app.UseStaticFiles();

// 5. CORS - Use environment-specific policy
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

// 6. Authentication
app.UseAuthentication();

// 7. Authorization
app.UseAuthorization();

// 8. Map controllers
app.MapControllers();

// 9. Map SignalR Hub
app.MapHub<ChatHub>("/chathub");

// 10. Create database and seed data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();