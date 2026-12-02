using InventarioUce.Comun.Resultados;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Servicios;

public interface IServicioPedidos
{
    Task<IReadOnlyList<PedidoResumenDto>> BuscarAsync(
        FiltroPedidoDto filtro,
        CancellationToken cancellationToken = default);

    Task<PedidoDetalleDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<PedidoDetalleDto>> CrearAsync(
        GuardarPedidoDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<PedidoDetalleDto>> ActualizarAsync(
        GuardarPedidoDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default);
}
