namespace InventarioUce.Comun.Resultados;

/// <summary>
/// Resultado estándar de una operación de negocio que devuelve datos.
/// </summary>
/// <typeparam name="T">Tipo de los datos de retorno.</typeparam>
public class ResultadoOperacion<T>
{
    public bool Exito { get; init; }

    public string Mensaje { get; init; } = string.Empty;

    public IReadOnlyList<string> Advertencias { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> Errores { get; init; } = Array.Empty<string>();

    public T? Datos { get; init; }

    public static ResultadoOperacion<T> Correcto(
        T datos,
        string mensaje = "Operación completada.",
        IEnumerable<string>? advertencias = null)
    {
        return new ResultadoOperacion<T>
        {
            Exito = true,
            Mensaje = mensaje,
            Datos = datos,
            Advertencias = advertencias is null ? Array.Empty<string>() : advertencias.ToList(),
            Errores = Array.Empty<string>()
        };
    }

    public static ResultadoOperacion<T> Fallido(
        string mensaje,
        IEnumerable<string>? errores = null,
        IEnumerable<string>? advertencias = null)
    {
        return new ResultadoOperacion<T>
        {
            Exito = false,
            Mensaje = mensaje,
            Datos = default,
            Advertencias = advertencias is null ? Array.Empty<string>() : advertencias.ToList(),
            Errores = errores is null ? new[] { mensaje } : errores.ToList()
        };
    }
}
