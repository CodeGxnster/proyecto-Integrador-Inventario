using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.Comun.Configuracion;
using InventarioUce.Entidades.Dtos;
using InventarioUce.Entidades.Pedidos;
using InventarioUce.Entidades.Productos;
using InventarioUce.LogicaNegocio.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InventarioUce.LogicaNegocio.Servicios;

public sealed class ServicioResumen : IServicioResumen
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IValidadorPermisos _validadorPermisos;
    private readonly OpcionesInventario _opcionesInventario;

    public ServicioResumen(
        IUnidadDeTrabajo unidadDeTrabajo,
        IValidadorPermisos validadorPermisos,
        IOptions<OpcionesInventario> opcionesInventario)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _validadorPermisos = validadorPermisos;
        _opcionesInventario = opcionesInventario.Value;
    }

    public async Task<ResumenPanelDto> ObtenerResumenAsync(
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        var productos = _unidadDeTrabajo
            .Repositorio<Product>()
            .Consultar()
            .AsNoTracking();

        var totalProductos = await productos.CountAsync(cancellationToken);
        var productosStockBajo = await productos
            .CountAsync(
                producto => producto.Stock < _opcionesInventario.UmbralExistenciaBajo,
                cancellationToken);

        var pedidos = _unidadDeTrabajo
            .Repositorio<Order>()
            .Consultar()
            .AsNoTracking();

        var totalPedidos = await pedidos.CountAsync(cancellationToken);

        var inicioDia = DateTime.Today;
        var finDia = inicioDia.AddDays(1);

        var ventasDelDia = await pedidos
            .Where(pedido => pedido.OrderDate >= inicioDia && pedido.OrderDate < finDia)
            .SumAsync(pedido => (decimal?)pedido.Total, cancellationToken) ?? 0m;

        return new ResumenPanelDto
        {
            TotalProductos = totalProductos,
            ProductosStockBajo = productosStockBajo,
            TotalPedidos = totalPedidos,
            VentasDelDia = ventasDelDia
        };
    }
}
