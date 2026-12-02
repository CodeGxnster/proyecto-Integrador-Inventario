using InventarioUce.Comun.Seguridad;
using Serilog;

namespace InventarioUce.LogicaNegocio.Seguridad;

public sealed class ValidadorPermisos : IValidadorPermisos
{
    private readonly ISesionActual _sesionActual;

    public ValidadorPermisos(ISesionActual sesionActual)
    {
        _sesionActual = sesionActual;
    }

    public void ExigirSesionActiva()
    {
        if (_sesionActual.EstaAutenticado && _sesionActual.Usuario is not null)
        {
            return;
        }

        Log.Warning("Se intentó ejecutar una operación protegida sin una sesión activa");
        throw new ExcepcionAutorizacion(
            "Debe iniciar sesión para realizar esta operación.");
    }

    public void ExigirRol(params string[] rolesPermitidos)
    {
        if (rolesPermitidos.Length == 0)
        {
            throw new ArgumentException(
                "Debe indicar al menos un rol permitido.",
                nameof(rolesPermitidos));
        }

        ExigirSesionActiva();

        var usuario = _sesionActual.Usuario!;

        if (rolesPermitidos.Contains(usuario.Role, StringComparer.OrdinalIgnoreCase))
        {
            return;
        }

        Log.Warning(
            "El usuario {Username} con rol {Role} intentó una operación reservada a {Roles}",
            usuario.Username,
            usuario.Role,
            string.Join(", ", rolesPermitidos));

        throw new ExcepcionAutorizacion(
            $"El rol {usuario.Role} no tiene permiso para realizar esta operación.");
    }

    public void ExigirAdministrador()
    {
        ExigirRol(RolesUsuario.Administrador);
    }
}
