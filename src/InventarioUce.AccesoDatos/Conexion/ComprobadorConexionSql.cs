using InventarioUce.Comun.Conexion;
using Microsoft.Data.SqlClient;

namespace InventarioUce.AccesoDatos.Conexion;

/// <summary>
/// Comprueba la conexión abriendo una conexión real y consultando el nombre
/// de la base de datos configurada.
/// </summary>
public sealed class ComprobadorConexionSql : IComprobadorConexion
{
    private readonly string _cadenaConexion;

    public ComprobadorConexionSql(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public ResultadoConexion Verificar()
    {
        try
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            conexion.Open();

            using var comando = conexion.CreateCommand();
            comando.CommandText = "SELECT DB_NAME();";
            var nombreBase = comando.ExecuteScalar() as string;

            return new ResultadoConexion(
                true,
                $"Conexión correcta con la base de datos {nombreBase ?? "sin nombre"}.");
        }
        catch (SqlException ex)
        {
            return new ResultadoConexion(
                false,
                "No fue posible conectarse a SQL Server. " +
                "Verifique que el servicio SQL Server Express esté iniciado, que el nombre del servidor sea correcto, " +
                "que la base de datos exista y que el usuario tenga permisos. " +
                $"Detalle técnico: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new ResultadoConexion(
                false,
                "No fue posible comprobar la conexión con la base de datos. " +
                $"Detalle técnico: {ex.Message}");
        }
    }
}
