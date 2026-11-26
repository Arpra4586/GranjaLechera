using Granja.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Granja.Infrastructure.Data;

public static class DbInitializer
{
    /// <summary>Aplica las migraciones y, si la BD está vacía, crea la granja con los valores de appsettings.</summary>
    public static async Task InicializarBaseDeDatosAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<GranjaDbContext>();
        var defaults = scope.ServiceProvider.GetRequiredService<IOptions<GranjaDefaultsOptions>>().Value;

        if (db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync(); // por si aún no se ha generado la migración

        if (await db.Granjas.AnyAsync())
            return;

        var granja = new GranjaLechera(defaults.Nombre, defaults.NumeroVacas, defaults.LitrosPorVaca);
        foreach (var p in defaults.Productos)
            granja.DefinirParametro(p.Tipo, p.Unidad, p.LitrosPorUnidad, p.VidaUtilDias, p.PrecioUnitario);
        db.Granjas.Add(granja);

        for (var i = 1; i <= defaults.NumeroVacas; i++)
            db.Vacas.Add(new Vaca($"V-{i:000}"));

        await db.SaveChangesAsync();
    }
}
