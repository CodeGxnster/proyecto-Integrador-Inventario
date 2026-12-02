using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InventarioUce.AccesoDatos.Contexto;

/// <summary>
/// Fábrica usada por las herramientas de EF Core en tiempo de diseño.
/// Lee la cadena de appsettings.json y, si no la encuentra, usa una cadena
/// local de desarrollo hacia SQL Server Express.
/// </summary>
public class InventarioDbContextFactory : IDesignTimeDbContextFactory<InventarioDbContext>
{
    private const string CadenaPorDefecto =
        "Server=localhost\\SQLEXPRESS;Database=InventarioUceDb;Trusted_Connection=True;" +
        "TrustServerCertificate=True;MultipleActiveResultSets=True;Connect Timeout=5";

    public InventarioDbContext CreateDbContext(string[] args)
    {
        var cadenaConexion = ObtenerCadenaConexion() ?? CadenaPorDefecto;

        var opciones = new DbContextOptionsBuilder<InventarioDbContext>()
            .UseSqlServer(cadenaConexion)
            .Options;

        return new InventarioDbContext(opciones);
    }

    private static string? ObtenerCadenaConexion()
    {
        var ruta = BuscarAppSettings();

        if (ruta is null)
        {
            return null;
        }

        try
        {
            using var documento = JsonDocument.Parse(File.ReadAllText(ruta));

            if (documento.RootElement.TryGetProperty("ConnectionStrings", out var cadenas) &&
                cadenas.TryGetProperty("InventarioUce", out var cadena))
            {
                return cadena.GetString();
            }
        }
        catch (JsonException)
        {
            return null;
        }

        return null;
    }

    private static string? BuscarAppSettings()
    {
        var directorio = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directorio is not null)
        {
            var enPresentacion = Path.Combine(
                directorio.FullName,
                "src",
                "InventarioUce.Presentacion",
                "appsettings.json");

            if (File.Exists(enPresentacion))
            {
                return enPresentacion;
            }

            var directo = Path.Combine(directorio.FullName, "appsettings.json");

            if (File.Exists(directo))
            {
                return directo;
            }

            directorio = directorio.Parent;
        }

        return null;
    }
}
