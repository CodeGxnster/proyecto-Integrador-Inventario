using InventarioUce.AccesoDatos.Conexion;
using InventarioUce.Comun.Conexion;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioUce.LogicaNegocio.Extensiones;

/// <summary>
/// Registra las dependencias de la aplicación. En esta etapa solo se registra
/// la comprobación de conexión; las etapas siguientes agregarán el contexto,
/// los repositorios y los servicios.
/// </summary>
public static class RegistroDependencias
{
    public static IServiceCollection AgregarInventario(
        this IServiceCollection servicios,
        string cadenaConexion)
    {
        servicios.AddSingleton<IComprobadorConexion>(
            _ => new ComprobadorConexionSql(cadenaConexion));

        return servicios;
    }
}
