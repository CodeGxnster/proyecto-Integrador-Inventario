using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Servicios;

public interface IServicioResumen
{
    Task<ResumenPanelDto> ObtenerResumenAsync(CancellationToken cancellationToken = default);
}
