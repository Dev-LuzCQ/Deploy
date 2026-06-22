

using Lab10_AlexanderEP.Application;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using Lab10_LuzCama.Domain.Ports.IService;
using Lab10_LuzCama.Infrastructure;
using Lab10_LuzCama.Infrastructure.Adapters.Services;
using Microsoft.EntityFrameworkCore;

namespace Lab10_AlexanderEP.Infrastructure.Configuration;

public static class InfrastructureServicesExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // MediatR — registra automáticamente todos los Handlers del assembly Application
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
            typeof(ApplicationAssemblyMarker).Assembly
        ));

        // DB Connection — soporta DATABASE_URL (Render) o ConnectionStrings:DefaultConnection
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
            string connectionString;
            if (!string.IsNullOrEmpty(databaseUrl))
            {
                var uri = new Uri(databaseUrl);
                var userInfo = uri.UserInfo.Split(':');
                connectionString = $"Host={uri.Host};Port={(uri.Port > 0 ? uri.Port : 5432)};" +
                                   $"Database={uri.AbsolutePath.TrimStart('/')};" +
                                   $"Username={userInfo[0]};Password={userInfo[1]};" +
                                   $"SSL Mode=Require;Trust Server Certificate=true";
            }
            else
            {
                connectionString = configuration.GetConnectionString("DefaultConnection")!;
            }
            options.UseNpgsql(connectionString);
        });

        // Infrastructure services
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }
}