using Amazon.S3;
using CampusExperiences.Application.Interfaces;
using CampusExperiences.Domain.Interfaces;
using CampusExperiences.Infrastructure.Common;
using CampusExperiences.Infrastructure.Data;
using CampusExperiences.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CampusExperiences.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            var connectionString = configuration["DB_CONNECTION"] 
                ?? "Host=localhost;Port=5432;Database=campusxp;Username=postgres;Password=postgres";
            
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // Redis
        services.AddSingleton<IConnectionMultiplexer>(provider =>
        {
            var connectionString = configuration["REDIS_CONNECTION"] ?? "localhost:6379";
            return ConnectionMultiplexer.Connect(connectionString);
        });

        // AWS S3
        services.AddDefaultAWSOptions(configuration.GetAWSOptions());
        services.AddAWSService<IAmazonS3>();

        // Services
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<IPaymentsService, StripePaymentsService>();
        services.AddScoped<IImageStore, S3ImageStore>();
        services.AddScoped<ISearchIndex, OpenSearchIndexService>();

        // Common services
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IIdGenerator, GuidIdGenerator>();

        return services;
    }
}
