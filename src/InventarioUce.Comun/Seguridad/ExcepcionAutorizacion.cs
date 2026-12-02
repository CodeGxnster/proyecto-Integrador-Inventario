namespace InventarioUce.Comun.Seguridad;

/// <summary>
/// Error producido cuando una operación requiere permisos que la sesión no tiene.
/// </summary>
public class ExcepcionAutorizacion : UnauthorizedAccessException
{
    public ExcepcionAutorizacion()
    {
    }

    public ExcepcionAutorizacion(string mensaje)
        : base(mensaje)
    {
    }

    public ExcepcionAutorizacion(string mensaje, Exception excepcionInterna)
        : base(mensaje, excepcionInterna)
    {
    }
}
