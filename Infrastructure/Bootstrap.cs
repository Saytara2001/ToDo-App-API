using Application.Abbstractions.Services;
using Application.Abbstractions.Token;
using Application.Abstractions.Services;
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Interceptors;
using Infrastructure.Options;
using Infrastructure.Repositories;
using Infrastructure.Services.Auth;
using Infrastructure.Services.Caching;
using Infrastructure.Services.Token;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace Infrastructure;

public static class Bootstrap
{
    public async static Task<IServiceCollection> AddInfrastructureStrapping(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IResponseCacheService, ResponseCacheService>();
        services.AddScoped<ITokenExtractor, TokenExtractor>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        services.AddAuth(configuration);
        services.AddDbConfigurations(configuration);

        services.AddSingleton<DatabaseInitializer>();

        using var serviceProvider = services.BuildServiceProvider();
        await serviceProvider.GetRequiredService<DatabaseInitializer>().InitializeDatabaseAsync();

        return services;
    }

    private static IServiceCollection AddDbConfigurations(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddIdentityCore<User>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;

            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        string connectionString = configuration.GetConnectionString("Database")!;
        string redisConnectionString = configuration.GetConnectionString("redis")!;

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("A Valid Database Connection string must be provided.");

        //services.AddSingleton<SoftDeleteEntitiesInterceptor>();
        services.AddSingleton<DeleteEntitiesInterceptor>();
        services.AddSingleton<AuditableEntitiesInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString);
            //options.AddInterceptors(sp.GetRequiredService<SoftDeleteEntitiesInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<DeleteEntitiesInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<AuditableEntitiesInterceptor>());
        });

        services.AddSingleton<IConnectionMultiplexer>((_) =>
        {
            return ConnectionMultiplexer.Connect(redisConnectionString);
        });

        return services;
    }

    private static IServiceCollection AddAuth(this IServiceCollection services,
      IConfiguration configuration)
    {
        var jwtSettings = new JwtSettings();
        configuration.GetSection(JwtSettings.SectionName).Bind(jwtSettings);

        services.Configure<JwtSettings>(
            configuration.GetSection(JwtSettings.SectionName));

        services.AddAuthentication(defaultScheme: JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Secret))
                };
            });

        return services;
    }
}
