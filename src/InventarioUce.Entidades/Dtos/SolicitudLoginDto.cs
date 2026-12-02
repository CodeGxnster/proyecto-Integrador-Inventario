namespace InventarioUce.Entidades.Dtos;

/// <summary>
/// Datos que envía el formulario de acceso.
/// </summary>
public class SolicitudLoginDto
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
