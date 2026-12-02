using InventarioUce.Comun.Configuracion;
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

            var servicios = new ServiceCollection();
            servicios.AddSingleton<IConfiguration>(configuracion);
            servicios.Configure<OpcionesAplicacion>(
                configuracion.GetSection(OpcionesAplicacion.Seccion));
            servicios.AddTransient<FrmPrincipal>();

            using var proveedor = servicios.BuildServiceProvider();

            var opciones = proveedor
                .GetRequiredService<IOptions<OpcionesAplicacion>>()
                .Value;

            Log.Information(
                "Iniciando {Aplicacion} versión {Version} en el entorno {Entorno}",
                opciones.Nombre,
                opciones.Version,
                opciones.Entorno);

            Application.Run(proveedor.GetRequiredService<FrmPrincipal>());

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
