namespace InventarioUce.Comun.Seguridad;

/// <summary>
/// Datos mínimos del usuario que mantiene la sesión actual.
/// </summary>
public sealed record UsuarioSesion(
    int Id,
    string Username,
    string FullName,
    string Role);
