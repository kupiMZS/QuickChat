using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuickChat.Core.Entities;
using QuickChat.Infrastructure;
using QuickChat.Infrastructure.Data;
using Scalar.AspNetCore;
using System.Text;
using QuickChat.Api.Hubs;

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

// 5. Add Identity (user management)
builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// 6. Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.ASCII.GetBytes(
    jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured"));

builder.Services.AddAuthentication(options =>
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
        IssuerSigningKey = new SymmetricSecurityKey(secretKey)
    };
    
    // Add this for SignalR JWT authentication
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
        }
    };
});

// 7. Add SignalR
builder.Services.AddSignalR();

// 8. Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        corsBuilder =>
        {
            corsBuilder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
        });
});

// ========== BUILD THE APP ==========

var app = builder.Build();

// ========== CONFIGURE MIDDLEWARE ==========

// 1. OpenAPI and Scalar UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
}

// 2. HTTPS redirection (skip in test environment)
if (!app.Environment.IsEnvironment("Test"))
{
    app.UseHttpsRedirection();
}

// Do not let the browser keep an old development client while the hub changes.
if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.Equals("/index.html") || context.Request.Path.Equals("/"))
        {
            context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            context.Response.Headers.Pragma = "no-cache";
            context.Response.Headers.Expires = "0";
        }

        await next();
    });
}

// 3. Serve static files (HTML, CSS, JS) - ADD THIS!
app.UseStaticFiles();

// 4. CORS
app.UseCors("AllowAll");

// 5. Authentication
app.UseAuthentication();

// 6. Authorization
app.UseAuthorization();

// 7. Map controllers
app.MapControllers();

// 8. Map SignalR Hub
app.MapHub<ChatHub>("/chathub");

// 9. Create database and seed data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();

// Make the Program class accessible to tests
public partial class Program { }
