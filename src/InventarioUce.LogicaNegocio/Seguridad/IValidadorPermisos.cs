namespace InventarioUce.LogicaNegocio.Seguridad;

/// <summary>
/// Comprueba que la sesión actual exista y tenga los roles necesarios.
/// </summary>
public interface IValidadorPermisos
{
    void ExigirSesionActiva();

    void ExigirRol(params string[] rolesPermitidos);

    void ExigirAdministrador();
}
