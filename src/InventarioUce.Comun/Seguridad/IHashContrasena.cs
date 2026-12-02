namespace InventarioUce.Comun.Seguridad;

/// <summary>
/// Genera y verifica hashes de contraseñas.
/// </summary>
public interface IHashContrasena
{
    string GenerarHash(string contrasena);

    bool Verificar(string contrasena, string hashAlmacenado);
}
