namespace InventarioUce.Comun.Seguridad;

/// <summary>
/// Estado de la sesión única de la aplicación de escritorio.
/// </summary>
public interface ISesionActual
{
    UsuarioSesion? Usuario { get; }

    bool EstaAutenticado { get; }

    bool EsAdministrador { get; }

    void IniciarSesion(UsuarioSesion usuario);

    void CerrarSesion();
}
