using InventarioUce.Comun.Resultados;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Servicios;

public interface IServicioClientes
{
    Task<IReadOnlyList<ClienteDto>> ListarAsync(
        string? textoBusqueda = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);

    Task<ClienteDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<ClienteDto>> CrearAsync(
        GuardarClienteDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion<ClienteDto>> ActualizarAsync(
        GuardarClienteDto dto,
        CancellationToken cancellationToken = default);

    Task<ResultadoOperacion> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default);
}
