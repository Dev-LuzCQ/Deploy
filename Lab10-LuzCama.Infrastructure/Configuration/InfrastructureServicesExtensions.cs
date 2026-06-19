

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

        // DB Connection
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseNpgsql(connectionString);
        });

        // Infrastructure services
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }
}