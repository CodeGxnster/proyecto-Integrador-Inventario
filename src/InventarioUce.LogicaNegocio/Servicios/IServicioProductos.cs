using InventarioUce.Comun.Resultados;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Servicios;

public interface IServicioProductos
{
    Task<IReadOnlyList<ProductoDto>> BuscarAsync(
        FiltroProductoDto filtro,
        CancellationToken cancellationToken = default);

    Task<ProductoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<ProductoDto>> CrearAsync(
        GuardarProductoDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<ProductoDto>> ActualizarAsync(
        GuardarProductoDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<ProductoDto>> AjustarStockAsync(
        AjusteStockDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default);
}
