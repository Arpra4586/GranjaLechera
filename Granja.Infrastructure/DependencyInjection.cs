using Granja.Domain.Interfaces;
using Granja.Infrastructure.Data;
using Granja.Infrastructure.Repositories;
using Granja.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Granja.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cadena = configuration.GetConnectionString("GranjaDb") ?? "Data Source=granja.db";
        services.AddDbContext<GranjaDbContext>(o => o.UseSqlite(cadena));
        services.Configure<GranjaDefaultsOptions>(configuration.GetSection(GranjaDefaultsOptions.Seccion));

        services.AddScoped<IGranjaRepository, GranjaRepository>();
        services.AddScoped<IVacaRepository, VacaRepository>();
        services.AddScoped<IProduccionRepository, ProduccionRepository>();
        services.AddScoped<ILoteRepository, LoteRepository>();
        services.AddScoped<IVentaRepository, VentaRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IClock, SystemClock>();

        return services;
    }
}
