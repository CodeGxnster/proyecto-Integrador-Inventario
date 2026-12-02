using System.Security.Cryptography;
using InventarioUce.Comun.Seguridad;

namespace InventarioUce.LogicaNegocio.Seguridad;

/// <summary>
/// Hash PBKDF2 con SHA-256, sal aleatoria de 16 bytes y 100.000 iteraciones.
/// El valor almacenado tiene el formato iteraciones.salBase64.hashBase64.
/// </summary>
public sealed class HashContrasenaPbkdf2 : IHashContrasena
{
    private const int Iteraciones = 100_000;
    private const int TamanoSal = 16;
    private const int TamanoHash = 32;

    public string GenerarHash(string contrasena)
    {
        ArgumentNullException.ThrowIfNull(contrasena);

        var sal = RandomNumberGenerator.GetBytes(TamanoSal);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            contrasena,
            sal,
            Iteraciones,
            HashAlgorithmName.SHA256,
            TamanoHash);

        return $"{Iteraciones}.{Convert.ToBase64String(sal)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string contrasena, string hashAlmacenado)
    {
        if (string.IsNullOrWhiteSpace(contrasena) || string.IsNullOrWhiteSpace(hashAlmacenado))
        {
            return false;
        }

        var partes = hashAlmacenado.Split('.');

        if (partes.Length != 3 || !int.TryParse(partes[0], out var iteraciones) || iteraciones <= 0)
        {
            return false;
        }

        byte[] sal;
        byte[] hashEsperado;

        try
        {
            sal = Convert.FromBase64String(partes[1]);
            hashEsperado = Convert.FromBase64String(partes[2]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (sal.Length == 0 || hashEsperado.Length == 0)
        {
            return false;
        }

        var hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
            contrasena,
            sal,
            iteraciones,
            HashAlgorithmName.SHA256,
            hashEsperado.Length);

        return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado);
    }
}
