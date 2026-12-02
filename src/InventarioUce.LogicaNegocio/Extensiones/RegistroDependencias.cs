using InventarioUce.AccesoDatos.Conexion;
using InventarioUce.AccesoDatos.Contexto;
using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.AccesoDatos.Repositorios;
using InventarioUce.Comun.Conexion;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioUce.LogicaNegocio.Extensiones;

/// <summary>
/// Registra las dependencias de la aplicación: comprobación de conexión,
/// contexto de EF Core, repositorios y unidad de trabajo.
/// </summary>
public static class RegistroDependencias
{
    public static IServiceCollection AgregarInventario(
        this IServiceCollection servicios,
        string cadenaConexion)
    {
        servicios.AddSingleton<IComprobadorConexion>(
            _ => new ComprobadorConexionSql(cadenaConexion));

        servicios.AddDbContext<InventarioDbContext>(
            opciones => opciones.UseSqlServer(cadenaConexion));

        servicios.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));
        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();

        return servicios;
    }
}
