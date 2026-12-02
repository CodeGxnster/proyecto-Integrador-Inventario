namespace InventarioUce.Comun.Configuracion;

/// <summary>
/// Opciones generales de la aplicación, leídas desde la sección Aplicacion.
/// </summary>
public sealed class OpcionesAplicacion
{
    public const string Seccion = "Aplicacion";

    public string Nombre { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;

    public string Entorno { get; set; } = string.Empty;
}
