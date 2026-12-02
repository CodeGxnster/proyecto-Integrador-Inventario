using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.Comun.Persistencia;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Usuarios;
using Serilog;

namespace InventarioUce.LogicaNegocio.Seguridad;

/// <summary>
/// Crea los usuarios de prueba admin y vendedor si todavía no existen.
/// </summary>
public sealed class SembradorUsuarios : IInicializadorDatos
{
    private const string UsuarioAdmin = "admin";
    private const string UsuarioVendedor = "vendedor";

    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IHashContrasena _hashContrasena;

    public SembradorUsuarios(
        IUnidadDeTrabajo unidadDeTrabajo,
        IHashContrasena hashContrasena)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _hashContrasena = hashContrasena;
    }

    public async Task InicializarAsync(CancellationToken cancellationToken = default)
    {
        var repositorio = _unidadDeTrabajo.Repositorio<User>();
        var usuarios = await repositorio.ListarAsync(cancellationToken);
        var creados = false;

        if (!usuarios.Any(usuario =>
                string.Equals(usuario.Username, UsuarioAdmin, StringComparison.OrdinalIgnoreCase)))
        {
            await repositorio.AgregarAsync(
                new User
                {
                    Username = UsuarioAdmin,
                    FullName = "Administrador del Sistema",
                    PasswordHash = _hashContrasena.GenerarHash("Admin123*"),
                    Role = RolesUsuario.Administrador,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                cancellationToken);

            creados = true;
        }

        if (!usuarios.Any(usuario =>
                string.Equals(usuario.Username, UsuarioVendedor, StringComparison.OrdinalIgnoreCase)))
        {
            await repositorio.AgregarAsync(
                new User
                {
                    Username = UsuarioVendedor,
                    FullName = "Vendedor de Tienda",
                    PasswordHash = _hashContrasena.GenerarHash("Vendedor123*"),
                    Role = RolesUsuario.Vendedor,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                cancellationToken);

            creados = true;
        }

        if (creados)
        {
            await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);
            Log.Information("Usuarios iniciales admin y vendedor verificados o creados");
        }
    }
}
