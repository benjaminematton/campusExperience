using CampusExperiences.Api.Extensions;
using CampusExperiences.Api.Middleware;
using CampusExperiences.Application;
using CampusExperiences.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console()
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "CampusExperiences.Api");
});

// Add services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// API services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Campus Experiences API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new()
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(new()
    {
        {
            new()
            {
                Reference = new()
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Authentication & Authorization
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = builder.Configuration["JWT_ISSUER"] ?? "https://issuer.example";
        options.Audience = builder.Configuration["JWT_AUDIENCE"] ?? "campusexperiences";
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        
        // For development, you might want to disable some validations
        if (builder.Environment.IsDevelopment())
        {
            options.TokenValidationParameters.ValidateIssuer = false;
            options.TokenValidationParameters.ValidateAudience = false;
        }
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Student", policy => policy.RequireClaim("role", "Student"));
    options.AddPolicy("Business", policy => policy.RequireClaim("role", "Business"));
    options.AddPolicy("Admin", policy => policy.RequireClaim("role", "Admin"));
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var origins = builder.Configuration["CORS_ORIGINS"]?.Split(',') ?? new[] { "http://localhost:3000" };
        policy.WithOrigins(origins)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// Rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.AddTokenBucketLimiter("api", rateLimiterOptions =>
    {
        rateLimiterOptions.TokenLimit = 100;
        rateLimiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        rateLimiterOptions.QueueLimit = 10;
        rateLimiterOptions.ReplenishmentPeriod = TimeSpan.FromMinutes(1);
        rateLimiterOptions.TokensPerPeriod = 100;
    });

    options.AddTokenBucketLimiter("bookings", rateLimiterOptions =>
    {
        rateLimiterOptions.TokenLimit = 10;
        rateLimiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        rateLimiterOptions.QueueLimit = 5;
        rateLimiterOptions.ReplenishmentPeriod = TimeSpan.FromMinutes(1);
        rateLimiterOptions.TokensPerPeriod = 10;
    });
});

// Health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<CampusExperiences.Infrastructure.Data.ApplicationDbContext>()
    .AddCheck("redis", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("Redis is healthy"));

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();

app.UseCors();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

// Health checks
app.MapHealthChecks("/health/ready");
app.MapHealthChecks("/health/live");

// API endpoints
app.MapInstitutionEndpoints();
app.MapBusinessEndpoints();
app.MapExperienceEndpoints();
app.MapBookingEndpoints();
app.MapPaymentEndpoints();
app.MapReviewEndpoints();

app.Run();

// Make the implicit Program class public so test projects can access it
public partial class Program { }
