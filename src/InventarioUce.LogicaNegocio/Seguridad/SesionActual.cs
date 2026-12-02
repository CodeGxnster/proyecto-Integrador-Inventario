using InventarioUce.Comun.Seguridad;

namespace InventarioUce.LogicaNegocio.Seguridad;

/// <summary>
/// Mantiene en memoria el usuario autenticado de esta instancia de la aplicación.
/// </summary>
public sealed class SesionActual : ISesionActual
{
    public UsuarioSesion? Usuario { get; private set; }

    public bool EstaAutenticado => Usuario is not null;

    public bool EsAdministrador =>
        string.Equals(Usuario?.Role, RolesUsuario.Administrador, StringComparison.OrdinalIgnoreCase);

    public void IniciarSesion(UsuarioSesion usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        Usuario = usuario;
    }

    public void CerrarSesion()
    {
        Usuario = null;
    }
}
