using FluentValidation;
using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.Comun.Configuracion;
using InventarioUce.Comun.Resultados;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Clientes;
using InventarioUce.Entidades.Dtos;
using InventarioUce.Entidades.Pedidos;
using InventarioUce.Entidades.Productos;
using InventarioUce.LogicaNegocio.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;

namespace InventarioUce.LogicaNegocio.Servicios;

public sealed class ServicioPedidos : IServicioPedidos
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IValidator<GuardarPedidoDto> _validador;
    private readonly IValidadorPermisos _validadorPermisos;
    private readonly ISesionActual _sesionActual;
    private readonly OpcionesInventario _opcionesInventario;

    public ServicioPedidos(
        IUnidadDeTrabajo unidadDeTrabajo,
        IValidator<GuardarPedidoDto> validador,
        IValidadorPermisos validadorPermisos,
        ISesionActual sesionActual,
        IOptions<OpcionesInventario> opcionesInventario)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _validador = validador;
        _validadorPermisos = validadorPermisos;
        _sesionActual = sesionActual;
        _opcionesInventario = opcionesInventario.Value;
    }

    public async Task<IReadOnlyList<PedidoResumenDto>> BuscarAsync(
        FiltroPedidoDto filtro,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        filtro ??= new FiltroPedidoDto();

        var consulta = _unidadDeTrabajo
            .Repositorio<Order>()
            .Consultar()
            .AsNoTracking()
            .AsQueryable();

        if (filtro.CustomerId is > 0)
        {
            consulta = consulta.Where(pedido => pedido.CustomerId == filtro.CustomerId.Value);
        }

        if (filtro.FechaDesde.HasValue)
        {
            var desde = filtro.FechaDesde.Value.Date;
            consulta = consulta.Where(pedido => pedido.OrderDate >= desde);
        }

        if (filtro.FechaHasta.HasValue)
        {
            var hasta = filtro.FechaHasta.Value.Date.AddDays(1);
            consulta = consulta.Where(pedido => pedido.OrderDate < hasta);
        }

        return await consulta
            .OrderByDescending(pedido => pedido.OrderDate)
            .ThenByDescending(pedido => pedido.Id)
            .Select(pedido => new PedidoResumenDto
            {
                Id = pedido.Id,
                CustomerId = pedido.CustomerId,
                CustomerName = pedido.Customer != null ? pedido.Customer.Name : string.Empty,
                CustomerDocument = pedido.Customer != null ? pedido.Customer.Document : string.Empty,
                UserId = pedido.UserId,
                UserName = pedido.User != null ? pedido.User.FullName : string.Empty,
                OrderDate = pedido.OrderDate,
                Total = pedido.Total,
                CantidadLineas = pedido.OrderDetails.Count
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PedidoDetalleDto?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        return await _unidadDeTrabajo
            .Repositorio<Order>()
            .Consultar()
            .AsNoTracking()
            .Where(pedido => pedido.Id == id)
            .Select(pedido => new PedidoDetalleDto
            {
                Id = pedido.Id,
                CustomerId = pedido.CustomerId,
                CustomerName = pedido.Customer != null ? pedido.Customer.Name : string.Empty,
                UserId = pedido.UserId,
                UserName = pedido.User != null ? pedido.User.FullName : string.Empty,
                OrderDate = pedido.OrderDate,
                Total = pedido.Total,
                Lineas = pedido.OrderDetails
                    .OrderBy(detalle => detalle.Id)
                    .Select(detalle => new LineaPedidoDto
                    {
                        Id = detalle.Id,
                        ProductId = detalle.ProductId,
                        ProductName = detalle.Product != null ? detalle.Product.Name : string.Empty,
                        Quantity = detalle.Quantity,
                        UnitPrice = detalle.UnitPrice,
                        Subtotal = detalle.Quantity * detalle.UnitPrice
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ResultadoOperacion<PedidoDetalleDto>> CrearAsync(
        GuardarPedidoDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        var validacion = await _validador.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "Revise los datos del pedido.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var cliente = await _unidadDeTrabajo
            .Repositorio<Customer>()
            .ObtenerPorIdAsync(dto.CustomerId, cancellationToken);

        if (cliente is null)
        {
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "El cliente seleccionado no existe.");
        }

        if (!cliente.IsActive)
        {
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "El cliente seleccionado está inactivo y no puede recibir pedidos nuevos.");
        }

        var usuario = _sesionActual.Usuario;

        if (usuario is null)
        {
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "No hay una sesión activa para registrar el pedido.");
        }

        try
        {
            await _unidadDeTrabajo.IniciarTransaccionAsync(cancellationToken);

            var productos = await CargarProductosAsync(dto.Lineas, cancellationToken);
            var errorStock = ValidarStockNuevo(dto.Lineas, productos);

            if (errorStock is not null)
            {
                await RevertirSeguroAsync(cancellationToken);
                return ResultadoOperacion<PedidoDetalleDto>.Fallido(errorStock);
            }

            var pedido = new Order
            {
                CustomerId = dto.CustomerId,
                UserId = usuario.Id,
                OrderDate = dto.OrderDate,
                Total = 0m
            };

            foreach (var linea in dto.Lineas)
            {
                var producto = productos[linea.ProductId];
                producto.Stock -= linea.Quantity;

                pedido.OrderDetails.Add(new OrderDetail
                {
                    ProductId = producto.Id,
                    Quantity = linea.Quantity,
                    UnitPrice = producto.Price
                });
            }

            pedido.Total = pedido.OrderDetails.Sum(detalle => detalle.Quantity * detalle.UnitPrice);

            await _unidadDeTrabajo.Repositorio<Order>().AgregarAsync(pedido, cancellationToken);
            await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);
            await _unidadDeTrabajo.ConfirmarTransaccionAsync(cancellationToken);

            var advertencias = CrearAdvertenciasStock(dto.Lineas, productos);
            Log.Information("Pedido creado con Id {Id} y total {Total}", pedido.Id, pedido.Total);

            var detalle = await ObtenerPorIdAsync(pedido.Id, cancellationToken);

            if (detalle is null)
            {
                return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                    "El pedido se guardó, pero no se pudo recuperar su detalle.");
            }

            return ResultadoOperacion<PedidoDetalleDto>.Correcto(
                detalle,
                "Pedido registrado correctamente.",
                advertencias);
        }
        catch (ExcepcionAutorizacion)
        {
            await RevertirSeguroAsync(cancellationToken);
            throw;
        }
        catch (Exception ex)
        {
            await RevertirSeguroAsync(cancellationToken);
            Log.Error(ex, "Error al crear el pedido");
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "No se pudo guardar el pedido. No se realizó ningún cambio parcial.");
        }
    }

    public async Task<ResultadoOperacion<PedidoDetalleDto>> ActualizarAsync(
        GuardarPedidoDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        var validacion = await _validador.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "Revise los datos del pedido.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var pedido = await CargarPedidoConSeguimientoAsync(dto.Id, cancellationToken);

        if (pedido is null)
        {
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "El pedido indicado no existe.");
        }

        var cliente = await _unidadDeTrabajo
            .Repositorio<Customer>()
            .ObtenerPorIdAsync(dto.CustomerId, cancellationToken);

        if (cliente is null)
        {
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "El cliente seleccionado no existe.");
        }

        if (dto.CustomerId != pedido.CustomerId && !cliente.IsActive)
        {
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "El cliente seleccionado está inactivo y no puede recibir pedidos.");
        }

        try
        {
            await _unidadDeTrabajo.IniciarTransaccionAsync(cancellationToken);

            var productos = await CargarProductosAsync(dto.Lineas, cancellationToken);

            foreach (var detalleAnterior in pedido.OrderDetails)
            {
                if (!productos.ContainsKey(detalleAnterior.ProductId))
                {
                    var productoAnterior = await _unidadDeTrabajo
                        .Repositorio<Product>()
                        .ObtenerPorIdAsync(detalleAnterior.ProductId, cancellationToken);

                    if (productoAnterior is null)
                    {
                        await RevertirSeguroAsync(cancellationToken);
                        return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                            "No se encontró un producto del pedido anterior.");
                    }

                    productos[productoAnterior.Id] = productoAnterior;
                }
            }

            var errorStock = ValidarStockActualizacion(dto.Lineas, pedido.OrderDetails, productos);

            if (errorStock is not null)
            {
                await RevertirSeguroAsync(cancellationToken);
                return ResultadoOperacion<PedidoDetalleDto>.Fallido(errorStock);
            }

            foreach (var detalleAnterior in pedido.OrderDetails)
            {
                productos[detalleAnterior.ProductId].Stock += detalleAnterior.Quantity;
            }

            var repositorioDetalles = _unidadDeTrabajo.Repositorio<OrderDetail>();

            foreach (var detalleAnterior in pedido.OrderDetails.ToList())
            {
                repositorioDetalles.Eliminar(detalleAnterior);
            }

            pedido.OrderDetails.Clear();
            pedido.CustomerId = dto.CustomerId;
            pedido.OrderDate = dto.OrderDate;
            pedido.Total = 0m;

            foreach (var linea in dto.Lineas)
            {
                var producto = productos[linea.ProductId];
                producto.Stock -= linea.Quantity;

                pedido.OrderDetails.Add(new OrderDetail
                {
                    ProductId = producto.Id,
                    Quantity = linea.Quantity,
                    UnitPrice = producto.Price
                });
            }

            pedido.Total = pedido.OrderDetails.Sum(detalle => detalle.Quantity * detalle.UnitPrice);
            _unidadDeTrabajo.Repositorio<Order>().Actualizar(pedido);

            await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);
            await _unidadDeTrabajo.ConfirmarTransaccionAsync(cancellationToken);

            var advertencias = CrearAdvertenciasStock(dto.Lineas, productos);
            Log.Information("Pedido actualizado con Id {Id} y total {Total}", pedido.Id, pedido.Total);

            var detalle = await ObtenerPorIdAsync(pedido.Id, cancellationToken);

            if (detalle is null)
            {
                return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                    "El pedido se actualizó, pero no se pudo recuperar su detalle.");
            }

            return ResultadoOperacion<PedidoDetalleDto>.Correcto(
                detalle,
                "Pedido actualizado correctamente.",
                advertencias);
        }
        catch (ExcepcionAutorizacion)
        {
            await RevertirSeguroAsync(cancellationToken);
            throw;
        }
        catch (Exception ex)
        {
            await RevertirSeguroAsync(cancellationToken);
            Log.Error(ex, "Error al actualizar el pedido {Id}", dto.Id);
            return ResultadoOperacion<PedidoDetalleDto>.Fallido(
                "No se pudo actualizar el pedido. No se realizó ningún cambio parcial.");
        }
    }

    public async Task<ResultadoOperacion> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirAdministrador();

        var pedido = await CargarPedidoConSeguimientoAsync(id, cancellationToken);

        if (pedido is null)
        {
            return ResultadoOperacion.Fallido("El pedido indicado no existe.");
        }

        try
        {
            await _unidadDeTrabajo.IniciarTransaccionAsync(cancellationToken);

            var detalles = pedido.OrderDetails.ToList();
            var idsProductos = detalles.Select(detalle => detalle.ProductId).Distinct().ToList();
            var productos = await _unidadDeTrabajo
                .Repositorio<Product>()
                .Consultar()
                .Where(producto => idsProductos.Contains(producto.Id))
                .ToListAsync(cancellationToken);

            var porId = productos.ToDictionary(producto => producto.Id);

            foreach (var detalle in detalles)
            {
                if (porId.TryGetValue(detalle.ProductId, out var producto))
                {
                    producto.Stock += detalle.Quantity;
                }
            }

            var repositorioDetalles = _unidadDeTrabajo.Repositorio<OrderDetail>();

            foreach (var detalle in detalles)
            {
                repositorioDetalles.Eliminar(detalle);
            }

            _unidadDeTrabajo.Repositorio<Order>().Eliminar(pedido);

            await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);
            await _unidadDeTrabajo.ConfirmarTransaccionAsync(cancellationToken);

            Log.Information("Pedido eliminado con Id {Id}; existencias devueltas", id);

            return ResultadoOperacion.Correcto(
                "Pedido eliminado correctamente. Las existencias fueron devueltas al inventario.");
        }
        catch (Exception ex)
        {
            await RevertirSeguroAsync(cancellationToken);
            Log.Error(ex, "Error al eliminar el pedido {Id}", id);
            return ResultadoOperacion.Fallido(
                "No se pudo eliminar el pedido. No se realizó ningún cambio parcial.");
        }
    }

    private async Task<Order?> CargarPedidoConSeguimientoAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _unidadDeTrabajo
            .Repositorio<Order>()
            .Consultar()
            .Include(pedido => pedido.OrderDetails)
            .FirstOrDefaultAsync(pedido => pedido.Id == id, cancellationToken);
    }

    private async Task<Dictionary<int, Product>> CargarProductosAsync(
        IEnumerable<GuardarLineaPedidoDto> lineas,
        CancellationToken cancellationToken)
    {
        var ids = lineas.Select(linea => linea.ProductId).Distinct().ToList();

        return await _unidadDeTrabajo
            .Repositorio<Product>()
            .Consultar()
            .Where(producto => ids.Contains(producto.Id))
            .ToDictionaryAsync(producto => producto.Id, cancellationToken);
    }

    private static string? ValidarStockNuevo(
        IEnumerable<GuardarLineaPedidoDto> lineas,
        IReadOnlyDictionary<int, Product> productos)
    {
        foreach (var linea in lineas)
        {
            if (!productos.TryGetValue(linea.ProductId, out var producto))
            {
                return $"El producto con Id {linea.ProductId} no existe.";
            }

            if (producto.Stock < linea.Quantity)
            {
                return $"No hay existencia suficiente de {producto.Name}. " +
                       $"Disponible: {producto.Stock}, solicitado: {linea.Quantity}.";
            }
        }

        return null;
    }

    private static string? ValidarStockActualizacion(
        IEnumerable<GuardarLineaPedidoDto> lineasNuevas,
        IEnumerable<OrderDetail> detallesAnteriores,
        IReadOnlyDictionary<int, Product> productos)
    {
        var devoluciones = detallesAnteriores
            .GroupBy(detalle => detalle.ProductId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(detalle => detalle.Quantity));

        foreach (var linea in lineasNuevas)
        {
            if (!productos.TryGetValue(linea.ProductId, out var producto))
            {
                return $"El producto con Id {linea.ProductId} no existe.";
            }

            devoluciones.TryGetValue(linea.ProductId, out var devolucion);
            var stockProyectado = producto.Stock + devolucion - linea.Quantity;

            if (stockProyectado < 0)
            {
                return $"No hay existencia suficiente de {producto.Name}. " +
                       $"Disponible después de devolver el pedido anterior: {producto.Stock + devolucion}, " +
                       $"solicitado: {linea.Quantity}.";
            }
        }

        return null;
    }

    private List<string> CrearAdvertenciasStock(
        IEnumerable<GuardarLineaPedidoDto> lineas,
        IReadOnlyDictionary<int, Product> productos)
    {
        var advertencias = new List<string>();
        var ids = lineas.Select(linea => linea.ProductId).Distinct();

        foreach (var id in ids)
        {
            if (!productos.TryGetValue(id, out var producto))
            {
                continue;
            }

            if (producto.Stock < _opcionesInventario.UmbralExistenciaBajo)
            {
                var mensaje = $"La existencia de {producto.Name} quedó en {producto.Stock}, " +
                              $"por debajo del umbral de {_opcionesInventario.UmbralExistenciaBajo}.";
                advertencias.Add(mensaje);
                Log.Warning("{Mensaje}", mensaje);
            }
        }

        return advertencias;
    }

    private async Task RevertirSeguroAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _unidadDeTrabajo.RevertirTransaccionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "No se pudo revertir la transacción del pedido");
        }
    }
}
