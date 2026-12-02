namespace InventarioUce.AccesoDatos.Contratos;

/// <summary>
/// Agrupa los repositorios y controla el guardado y las transacciones
/// de una unidad de trabajo.
/// </summary>
public interface IUnidadDeTrabajo : IDisposable, IAsyncDisposable
{
    IRepositorio<T> Repositorio<T>() where T : class;

    Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default);

    Task IniciarTransaccionAsync(CancellationToken cancellationToken = default);

    Task ConfirmarTransaccionAsync(CancellationToken cancellationToken = default);

    Task RevertirTransaccionAsync(CancellationToken cancellationToken = default);
}
