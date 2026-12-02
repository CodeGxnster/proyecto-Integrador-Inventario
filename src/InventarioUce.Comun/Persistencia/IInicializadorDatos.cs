namespace InventarioUce.Comun.Persistencia;

/// <summary>
/// Contrato para las cargas iniciales de datos que se ejecutan al arrancar
/// la aplicación. Cada implementación debe ser idempotente.
/// </summary>
public interface IInicializadorDatos
{
    Task InicializarAsync(CancellationToken cancellationToken = default);
}
