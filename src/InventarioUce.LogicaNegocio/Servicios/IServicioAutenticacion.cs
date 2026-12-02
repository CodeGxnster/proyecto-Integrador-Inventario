using InventarioUce.Comun.Resultados;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Servicios;

public interface IServicioAutenticacion
{
    Task<ResultadoOperacion<UsuarioSesion>> IniciarSesionAsync(
        SolicitudLoginDto solicitud,
        CancellationToken cancellationToken = default);

    void CerrarSesion();
}
