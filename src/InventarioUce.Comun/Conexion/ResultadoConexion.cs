namespace InventarioUce.Comun.Conexion;

/// <summary>
/// Resultado de una comprobación de conexión con la base de datos.
/// </summary>
public sealed record ResultadoConexion(bool Exito, string Mensaje);
