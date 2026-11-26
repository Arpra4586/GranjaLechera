using Granja.Domain.Interfaces;
using Granja.Infrastructure.Data;

namespace Granja.Infrastructure.Repositories;

/// <summary>
/// SaveChangesAsync de EF Core guarda todos los cambios rastreados en UNA transacción:
/// si algo falla, no se guarda nada (venta atómica).
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly GranjaDbContext _db;

    public UnitOfWork(GranjaDbContext db) => _db = db;

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
