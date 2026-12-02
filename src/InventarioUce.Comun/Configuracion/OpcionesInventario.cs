namespace InventarioUce.Comun.Configuracion;

/// <summary>
/// Opciones relacionadas con el control de existencias.
/// </summary>
public sealed class OpcionesInventario
{
    public const string Seccion = "Inventario";

    public int UmbralExistenciaBajo { get; set; } = 5;
}
