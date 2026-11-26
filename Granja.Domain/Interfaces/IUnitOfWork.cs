namespace Granja.Domain.Interfaces;

/// <summary>Confirma todos los cambios pendientes en UNA sola transacción.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}
