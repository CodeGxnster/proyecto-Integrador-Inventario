namespace InventarioUce.Comun.Conexion;

/// <summary>
/// Contrato para verificar que la base de datos configurada responde.
/// </summary>
public interface IComprobadorConexion
{
    ResultadoConexion Verificar();
}
