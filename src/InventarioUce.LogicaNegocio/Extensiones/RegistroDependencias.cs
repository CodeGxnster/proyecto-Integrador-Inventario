using InventarioUce.AccesoDatos.Conexion;
using InventarioUce.AccesoDatos.Contexto;
using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.AccesoDatos.Repositorios;
using InventarioUce.AccesoDatos.Semillas;
using InventarioUce.Comun.Conexion;
using InventarioUce.Comun.Persistencia;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Dtos;
using InventarioUce.LogicaNegocio.Seguridad;
using InventarioUce.LogicaNegocio.Servicios;
using InventarioUce.LogicaNegocio.Validadores;
using FluentValidation;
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
        servicios.AddScoped<IInicializadorDatos, SembradorDatosIniciales>();

        servicios.AddSingleton<IHashContrasena, HashContrasenaPbkdf2>();
        servicios.AddSingleton<ISesionActual, SesionActual>();

        servicios.AddScoped<IValidator<SolicitudLoginDto>, SolicitudLoginValidator>();
        servicios.AddScoped<IValidator<GuardarCategoriaDto>, GuardarCategoriaValidator>();
        servicios.AddScoped<IValidator<GuardarProductoDto>, GuardarProductoValidator>();
        servicios.AddScoped<IValidator<AjusteStockDto>, AjusteStockValidator>();
        servicios.AddScoped<IValidator<GuardarClienteDto>, GuardarClienteValidator>();
        servicios.AddScoped<IValidator<GuardarPedidoDto>, GuardarPedidoValidator>();
        servicios.AddScoped<IValidadorPermisos, ValidadorPermisos>();
        servicios.AddScoped<IServicioAutenticacion, ServicioAutenticacion>();
        servicios.AddScoped<IServicioCategorias, ServicioCategorias>();
        servicios.AddScoped<IServicioProductos, ServicioProductos>();
        servicios.AddScoped<IServicioClientes, ServicioClientes>();
        servicios.AddScoped<IServicioPedidos, ServicioPedidos>();
        servicios.AddScoped<IServicioResumen, ServicioResumen>();
        servicios.AddScoped<IInicializadorDatos, SembradorUsuarios>();

        return servicios;
    }
}
