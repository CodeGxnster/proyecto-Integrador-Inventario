namespace InventarioUce.AccesoDatos.Contratos;

/// <summary>
/// Operaciones comunes de acceso a una entidad.
/// </summary>
/// <typeparam name="T">Entidad del dominio.</typeparam>
public interface IRepositorio<T> where T : class
{
    /// <summary>
    /// Devuelve una consulta componible con seguimiento de cambios.
    /// </summary>
    IQueryable<T> Consultar();

    /// <summary>
    /// Busca una entidad por su clave primaria manteniendo el seguimiento.
    /// </summary>
    Task<T?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Devuelve todas las entidades sin seguimiento de cambios.
    /// </summary>
    Task<IReadOnlyList<T>> ListarAsync(CancellationToken cancellationToken = default);

    Task AgregarAsync(T entidad, CancellationToken cancellationToken = default);

    void Actualizar(T entidad);

    void Eliminar(T entidad);
}
