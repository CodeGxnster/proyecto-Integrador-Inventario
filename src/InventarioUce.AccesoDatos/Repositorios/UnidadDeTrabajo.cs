using InventarioUce.AccesoDatos.Contexto;
using InventarioUce.AccesoDatos.Contratos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace InventarioUce.AccesoDatos.Repositorios;

/// <summary>
/// Unidad de trabajo que comparte un contexto y una transacción entre
/// todos los repositorios de la misma operación.
/// </summary>
public sealed class UnidadDeTrabajo : IUnidadDeTrabajo
{
    private readonly InventarioDbContext _contexto;
    private readonly Dictionary<Type, object> _repositorios = new();
    private IDbContextTransaction? _transaccion;
    private bool _liberada;

    public UnidadDeTrabajo(InventarioDbContext contexto)
    {
        _contexto = contexto;
    }

    public IRepositorio<T> Repositorio<T>() where T : class
    {
        if (_repositorios.TryGetValue(typeof(T), out var repositorioExistente))
        {
            return (IRepositorio<T>)repositorioExistente;
        }

        var repositorio = new Repositorio<T>(_contexto);
        _repositorios[typeof(T)] = repositorio;
        return repositorio;
    }

    public Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default)
    {
        return _contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task IniciarTransaccionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaccion is not null)
        {
            throw new InvalidOperationException("Ya hay una transacción activa en la unidad de trabajo.");
        }

        _transaccion = await _contexto.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task ConfirmarTransaccionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaccion is null)
        {
            return;
        }

        await _transaccion.CommitAsync(cancellationToken);
        await _transaccion.DisposeAsync();
        _transaccion = null;
    }

    public async Task RevertirTransaccionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaccion is null)
        {
            return;
        }

        await _transaccion.RollbackAsync(cancellationToken);
        await _transaccion.DisposeAsync();
        _transaccion = null;
    }

    public void Dispose()
    {
        if (_liberada)
        {
            return;
        }

        if (_transaccion is not null)
        {
            try
            {
                _transaccion.Rollback();
            }
            catch
            {
                // La transacción ya pudo haber sido cerrada por SQL Server.
            }

            _transaccion.Dispose();
            _transaccion = null;
        }

        _repositorios.Clear();
        _contexto.Dispose();
        _liberada = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (_liberada)
        {
            return;
        }

        if (_transaccion is not null)
        {
            try
            {
                await _transaccion.RollbackAsync();
            }
            catch
            {
                // La transacción ya pudo haber sido cerrada por SQL Server.
            }

            await _transaccion.DisposeAsync();
            _transaccion = null;
        }

        _repositorios.Clear();
        await _contexto.DisposeAsync();
        _liberada = true;
    }
}
