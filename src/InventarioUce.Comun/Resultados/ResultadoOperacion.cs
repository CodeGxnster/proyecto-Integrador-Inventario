namespace InventarioUce.Comun.Resultados;

/// <summary>
/// Resultado estándar de una operación de negocio sin datos de retorno.
/// </summary>
public class ResultadoOperacion
{
    public bool Exito { get; init; }

    public string Mensaje { get; init; } = string.Empty;

    public IReadOnlyList<string> Advertencias { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> Errores { get; init; } = Array.Empty<string>();

    public static ResultadoOperacion Correcto(
        string mensaje = "Operación completada.",
        IEnumerable<string>? advertencias = null)
    {
        return new ResultadoOperacion
        {
            Exito = true,
            Mensaje = mensaje,
            Advertencias = advertencias is null ? Array.Empty<string>() : advertencias.ToList(),
            Errores = Array.Empty<string>()
        };
    }

    public static ResultadoOperacion Fallido(
        string mensaje,
        IEnumerable<string>? errores = null,
        IEnumerable<string>? advertencias = null)
    {
        return new ResultadoOperacion
        {
            Exito = false,
            Mensaje = mensaje,
            Advertencias = advertencias is null ? Array.Empty<string>() : advertencias.ToList(),
            Errores = errores is null ? new[] { mensaje } : errores.ToList()
        };
    }
}
