using InventarioUce.Comun.Resultados;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Servicios;

public interface IServicioCategorias
{
    Task<IReadOnlyList<CategoriaDto>> ListarAsync(CancellationToken cancellationToken = default);

    Task<CategoriaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<CategoriaDto>> CrearAsync(
        GuardarCategoriaDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<CategoriaDto>> ActualizarAsync(
        GuardarCategoriaDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default);
}
