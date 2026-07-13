using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuickChat.Core.Entities;
using QuickChat.Infrastructure;
using QuickChat.Infrastructure.Data;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ========== ADD SERVICES ==========

// 1. Add Controllers
builder.Services.AddControllers();

// 2. Add OpenAPI
builder.Services.AddOpenApi();

// 3. Add Infrastructure (database)
if (builder.Environment.IsEnvironment("Test"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer("Server=localhost;Database=QuickChatTestDb_Integration;User Id=sa;Password=MyDev@2026;Trusted_Connection=false;Encrypt=false;TrustServerCertificate=true;"));
}
else
{
    builder.Services.AddInfrastructure(builder.Configuration);
}

// 4. Add Identity (user management)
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

// 5. Add JWT Authentication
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
});

// 6. Add CORS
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

// 1. Global exception handler
app.UseMiddleware<global::QuickChat.Api.Middleware.GlobalExceptionMiddleware>();

// 2. OpenAPI and Scalar UI
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Test"))
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
}

// 3. HTTPS redirection (skip in test environment)
if (!app.Environment.IsEnvironment("Test"))
{
    app.UseHttpsRedirection();
}

// 4. CORS
app.UseCors("AllowAll");

// 5. Authentication
app.UseAuthentication();

// 6. Authorization
app.UseAuthorization();

// 7. Map controllers
app.MapControllers();

// 8. Create database and seed data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();

// Make the Program class accessible to tests
public partial class Program { }