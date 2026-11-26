using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Granja.Infrastructure.Data;

/// <summary>Usada solo por "dotnet ef" para crear migraciones en tiempo de diseño.</summary>
public class GranjaDbContextFactory : IDesignTimeDbContextFactory<GranjaDbContext>
{
    public GranjaDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GranjaDbContext>()
            .UseSqlite("Data Source=granja.db")
            .Options;
        return new GranjaDbContext(options);
    }
}
