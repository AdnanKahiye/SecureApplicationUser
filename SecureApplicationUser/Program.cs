using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SecureApplicationUser.Models;
using SecureApplicationUser.Services;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Controllers + OpenAPI/Swagger
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// EF Core (SQLite)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=safevault.db"));

// Your services
builder.Services.AddScoped<JwtService>();
builder.Services.AddSingleton<PasswordService>();

// JWT Authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// Authorization (RBAC via [Authorize(Roles="Admin")])
builder.Services.AddAuthorization();

// Rate Limiting (basic protection against brute force / abuse)
builder.Services.AddRateLimiter(options =>
{
    // Global limiter example (tune values to your needs)
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        // per-IP partition (fallback if remote IP is null)
        var key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: key,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 60,              // 60 requests
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });
});

// Swagger security (so you can paste JWT token in Swagger UI)
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "SafeVault API", Version = "v1" });

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste ONLY your JWT token here.",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    c.AddSecurityDefinition("Bearer", jwtSecurityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});

var app = builder.Build();

// Production security: HTTPS + HSTS
if (!app.Environment.IsDevelopment())
{
    app.UseHsts(); // HSTS recommended for production
}
app.UseHttpsRedirection(); // HTTPS redirection recommended generally
// (Microsoft guidance: UseHttpsRedirection + UseHsts for production) :contentReference[oaicite:1]{index=1}

// Basic security headers middleware (API-friendly)
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    // If you serve a browser UI from same app, consider a stricter CSP.
    await next();
});

// Swagger/OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI();

// Rate limiting middleware
app.UseRateLimiter(); // requires AddRateLimiter in services :contentReference[oaicite:2]{index=2}

// IMPORTANT ORDER: Authentication THEN Authorization :contentReference[oaicite:3]{index=3}
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
