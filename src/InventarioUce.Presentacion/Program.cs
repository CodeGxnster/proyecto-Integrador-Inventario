using InventarioUce.Comun.Configuracion;
using InventarioUce.Comun.Conexion;
using InventarioUce.Comun.Persistencia;
using InventarioUce.Comun.Seguridad;
using InventarioUce.LogicaNegocio.Extensiones;
using InventarioUce.LogicaNegocio.Servicios;
using InventarioUce.Presentacion.Formularios;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;

namespace InventarioUce.Presentacion;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        IConfiguration configuracion;

        try
        {
            configuracion = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuracion)
                .CreateLogger();
        }
        catch (Exception ex)
        {
            MostrarError(
                "No se pudo iniciar la aplicación",
                $"No se pudo cargar la configuración desde appsettings.json.{Environment.NewLine}{Environment.NewLine}{ex.Message}");
            return;
        }

        try
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (_, args) =>
            {
                Log.Error(args.Exception, "Excepción no controlada en la interfaz de usuario");
                MostrarError(
                    "Ocurrió un error inesperado",
                    "La aplicación encontró un error en la interfaz. El detalle quedó registrado en el archivo de log.");
            };

            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is not Exception excepcion)
                {
                    return;
                }

                Log.Fatal(excepcion, "Excepción no controlada en el proceso");
                MostrarError(
                    "Ocurrió un error fatal",
                    $"La aplicación encontró un error no controlado.{Environment.NewLine}{Environment.NewLine}{excepcion.Message}");
            };

            var cadenaConexion = configuracion.GetConnectionString("InventarioUce");

            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                Log.Error("No se encontró la cadena de conexión InventarioUce");
                MostrarError(
                    "Configuración incompleta",
                    "No se encontró la cadena de conexión InventarioUce en appsettings.json.");
                return;
            }

            var servicios = new ServiceCollection();
            servicios.AddSingleton<IConfiguration>(configuracion);
            servicios.Configure<OpcionesAplicacion>(
                configuracion.GetSection(OpcionesAplicacion.Seccion));
            servicios.Configure<OpcionesInventario>(
                configuracion.GetSection(OpcionesInventario.Seccion));
            servicios.AgregarInventario(cadenaConexion);
            servicios.AddTransient<FrmLogin>();
            servicios.AddTransient<FrmPrincipal>();
            servicios.AddTransient<FrmCategorias>();
            servicios.AddTransient<FrmProductos>();
            servicios.AddTransient<FrmClientes>();
            servicios.AddTransient<FrmPedidos>();

            using var proveedor = servicios.BuildServiceProvider();

            var comprobacion = proveedor
                .GetRequiredService<IComprobadorConexion>()
                .Verificar();

            if (!comprobacion.Exito)
            {
                Log.Error("No se pudo verificar la conexión con la base de datos: {Mensaje}", comprobacion.Mensaje);
                MostrarError(
                    "Base de datos no disponible",
                    $"{comprobacion.Mensaje}{Environment.NewLine}{Environment.NewLine}" +
                    "Ejecute el script database/crear_base.sql y vuelva a intentarlo.");
                return;
            }

            Log.Information("Conexión con la base de datos verificada: {Mensaje}", comprobacion.Mensaje);

            try
            {
                using var alcance = proveedor.CreateScope();
                var inicializadores = alcance.ServiceProvider.GetServices<IInicializadorDatos>();

                foreach (var inicializador in inicializadores)
                {
                    inicializador.InicializarAsync().GetAwaiter().GetResult();
                }

                Log.Information("Datos iniciales verificados correctamente");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "No se pudieron preparar los datos iniciales");
                MostrarError(
                    "Datos iniciales no disponibles",
                    $"No se pudieron preparar los datos iniciales de la base de datos.{Environment.NewLine}{Environment.NewLine}" +
                    $"{ex.Message}{Environment.NewLine}{Environment.NewLine}" +
                    "Verifique que la migración de la base de datos esté aplicada.");
                return;
            }

            var opciones = proveedor
                .GetRequiredService<IOptions<OpcionesAplicacion>>()
                .Value;

            Log.Information(
                "Iniciando {Aplicacion} versión {Version} en el entorno {Entorno}",
                opciones.Nombre,
                opciones.Version,
                opciones.Entorno);

            var sesionActual = proveedor.GetRequiredService<ISesionActual>();

            while (true)
            {
                DialogResult resultadoLogin;

                using (var alcanceLogin = proveedor.CreateScope())
                {
                    var login = alcanceLogin.ServiceProvider.GetRequiredService<FrmLogin>();
                    resultadoLogin = login.ShowDialog();
                }

                if (resultadoLogin != DialogResult.OK || !sesionActual.EstaAutenticado)
                {
                    break;
                }

                using (var alcancePrincipal = proveedor.CreateScope())
                {
                    var principal = alcancePrincipal.ServiceProvider.GetRequiredService<FrmPrincipal>();
                    Application.Run(principal);

                    if (!principal.CierreSesionSolicitado)
                    {
                        break;
                    }

                    alcancePrincipal.ServiceProvider
                        .GetRequiredService<IServicioAutenticacion>()
                        .CerrarSesion();
                }
            }

            Log.Information("Finalizando la aplicación");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Error fatal durante el arranque de la aplicación");
            MostrarError(
                "Error fatal al iniciar",
                $"La aplicación no pudo iniciar correctamente.{Environment.NewLine}{Environment.NewLine}{ex.Message}");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static void MostrarError(string titulo, string detalle)
    {
        MessageBox.Show(
            detalle,
            titulo,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
