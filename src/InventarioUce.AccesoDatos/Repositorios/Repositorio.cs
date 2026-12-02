using InventarioUce.AccesoDatos.Contexto;
using InventarioUce.AccesoDatos.Contratos;
using Microsoft.EntityFrameworkCore;

namespace InventarioUce.AccesoDatos.Repositorios;

/// <summary>
/// Implementación genérica de acceso a datos sobre <see cref="InventarioDbContext"/>.
/// </summary>
public class Repositorio<T> : IRepositorio<T> where T : class
{
    private readonly DbSet<T> _conjunto;

    public Repositorio(InventarioDbContext contexto)
    {
        _conjunto = contexto.Set<T>();
    }

    public IQueryable<T> Consultar()
    {
        return _conjunto.AsQueryable();
    }

    public async Task<T?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _conjunto.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        return await _conjunto
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task AgregarAsync(
        T entidad,
        CancellationToken cancellationToken = default)
    {
        await _conjunto.AddAsync(entidad, cancellationToken);
    }

    public void Actualizar(T entidad)
    {
        _conjunto.Update(entidad);
    }

    public void Eliminar(T entidad)
    {
        _conjunto.Remove(entidad);
    }
}
