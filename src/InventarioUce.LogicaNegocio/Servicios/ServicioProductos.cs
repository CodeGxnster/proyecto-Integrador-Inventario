using FluentValidation;
using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.Comun.Configuracion;
using InventarioUce.Comun.Resultados;
using InventarioUce.Entidades.Categorias;
using InventarioUce.Entidades.Dtos;
using InventarioUce.Entidades.Pedidos;
using InventarioUce.Entidades.Productos;
using InventarioUce.LogicaNegocio.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;

namespace InventarioUce.LogicaNegocio.Servicios;

public sealed class ServicioProductos : IServicioProductos
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IValidator<GuardarProductoDto> _validadorProducto;
    private readonly IValidator<AjusteStockDto> _validadorAjuste;
    private readonly IValidadorPermisos _validadorPermisos;
    private readonly OpcionesInventario _opcionesInventario;

    public ServicioProductos(
        IUnidadDeTrabajo unidadDeTrabajo,
        IValidator<GuardarProductoDto> validadorProducto,
        IValidator<AjusteStockDto> validadorAjuste,
        IValidadorPermisos validadorPermisos,
        IOptions<OpcionesInventario> opcionesInventario)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _validadorProducto = validadorProducto;
        _validadorAjuste = validadorAjuste;
        _validadorPermisos = validadorPermisos;
        _opcionesInventario = opcionesInventario.Value;
    }

    public async Task<IReadOnlyList<ProductoDto>> BuscarAsync(
        FiltroProductoDto filtro,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        filtro ??= new FiltroProductoDto();

        var consulta = _unidadDeTrabajo
            .Repositorio<Product>()
            .Consultar()
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro.TextoBusqueda))
        {
            var texto = filtro.TextoBusqueda.Trim();
            consulta = consulta.Where(producto => producto.Name.Contains(texto));
        }

        if (filtro.CategoryId is > 0)
        {
            consulta = consulta.Where(producto => producto.CategoryId == filtro.CategoryId.Value);
        }

        return await consulta
            .OrderBy(producto => producto.Name)
            .Select(producto => new ProductoDto
            {
                Id = producto.Id,
                Name = producto.Name,
                Price = producto.Price,
                Stock = producto.Stock,
                CategoryId = producto.CategoryId,
                CategoryName = producto.Category != null ? producto.Category.Name : string.Empty,
                StockBajo = producto.Stock < _opcionesInventario.UmbralExistenciaBajo
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductoDto?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        return await _unidadDeTrabajo
            .Repositorio<Product>()
            .Consultar()
            .AsNoTracking()
            .Where(producto => producto.Id == id)
            .Select(producto => new ProductoDto
            {
                Id = producto.Id,
                Name = producto.Name,
                Price = producto.Price,
                Stock = producto.Stock,
                CategoryId = producto.CategoryId,
                CategoryName = producto.Category != null ? producto.Category.Name : string.Empty,
                StockBajo = producto.Stock < _opcionesInventario.UmbralExistenciaBajo
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ResultadoOperacion<ProductoDto>> CrearAsync(
        GuardarProductoDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirAdministrador();

        var validacion = await _validadorProducto.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<ProductoDto>.Fallido(
                "Revise los datos del producto.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var categoria = await _unidadDeTrabajo
            .Repositorio<Category>()
            .ObtenerPorIdAsync(dto.CategoryId, cancellationToken);

        if (categoria is null)
        {
            return ResultadoOperacion<ProductoDto>.Fallido(
                "La categoría seleccionada no existe.");
        }

        var entidad = new Product
        {
            Name = dto.Name.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId
        };

        await _unidadDeTrabajo.Repositorio<Product>().AgregarAsync(entidad, cancellationToken);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        var advertencia = CrearAdvertenciaStock(entidad);

        if (advertencia is not null)
        {
            Log.Warning("Producto creado con existencia baja: {Nombre}, existencia {Stock}", entidad.Name, entidad.Stock);
        }

        Log.Information("Producto creado: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion<ProductoDto>.Correcto(
            Mapear(entidad, categoria.Name),
            "Producto creado correctamente.",
            advertencia is null ? null : new[] { advertencia });
    }

    public async Task<ResultadoOperacion<ProductoDto>> ActualizarAsync(
        GuardarProductoDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirAdministrador();

        var validacion = await _validadorProducto.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<ProductoDto>.Fallido(
                "Revise los datos del producto.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var repositorio = _unidadDeTrabajo.Repositorio<Product>();
        var entidad = await repositorio.ObtenerPorIdAsync(dto.Id, cancellationToken);

        if (entidad is null)
        {
            return ResultadoOperacion<ProductoDto>.Fallido(
                "El producto indicado no existe.");
        }

        var categoria = await _unidadDeTrabajo
            .Repositorio<Category>()
            .ObtenerPorIdAsync(dto.CategoryId, cancellationToken);

        if (categoria is null)
        {
            return ResultadoOperacion<ProductoDto>.Fallido(
                "La categoría seleccionada no existe.");
        }

        entidad.Name = dto.Name.Trim();
        entidad.Price = dto.Price;
        entidad.Stock = dto.Stock;
        entidad.CategoryId = dto.CategoryId;

        repositorio.Actualizar(entidad);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        var advertencia = CrearAdvertenciaStock(entidad);

        if (advertencia is not null)
        {
            Log.Warning("Producto actualizado con existencia baja: {Nombre}, existencia {Stock}", entidad.Name, entidad.Stock);
        }

        Log.Information("Producto actualizado: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion<ProductoDto>.Correcto(
            Mapear(entidad, categoria.Name),
            "Producto actualizado correctamente.",
            advertencia is null ? null : new[] { advertencia });
    }

    public async Task<ResultadoOperacion<ProductoDto>> AjustarStockAsync(
        AjusteStockDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirAdministrador();

        var validacion = await _validadorAjuste.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<ProductoDto>.Fallido(
                "Revise el ajuste de existencia.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var repositorio = _unidadDeTrabajo.Repositorio<Product>();
        var entidad = await repositorio.ObtenerPorIdAsync(dto.ProductId, cancellationToken);

        if (entidad is null)
        {
            return ResultadoOperacion<ProductoDto>.Fallido(
                "El producto indicado no existe.");
        }

        var categoria = await _unidadDeTrabajo
            .Repositorio<Category>()
            .ObtenerPorIdAsync(entidad.CategoryId, cancellationToken);

        entidad.Stock = dto.NuevoStock;
        repositorio.Actualizar(entidad);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        var advertencia = CrearAdvertenciaStock(entidad);

        if (advertencia is not null)
        {
            Log.Warning("Ajuste de existencia dejó el producto {Nombre} bajo el umbral, existencia {Stock}", entidad.Name, entidad.Stock);
        }

        Log.Information("Existencia ajustada para {Nombre}: {Stock}", entidad.Name, entidad.Stock);

        return ResultadoOperacion<ProductoDto>.Correcto(
            Mapear(entidad, categoria?.Name ?? string.Empty),
            "Existencia ajustada correctamente.",
            advertencia is null ? null : new[] { advertencia });
    }

    public async Task<ResultadoOperacion> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirAdministrador();

        var repositorio = _unidadDeTrabajo.Repositorio<Product>();
        var entidad = await repositorio.ObtenerPorIdAsync(id, cancellationToken);

        if (entidad is null)
        {
            return ResultadoOperacion.Fallido("El producto indicado no existe.");
        }

        var apareceEnPedidos = await _unidadDeTrabajo
            .Repositorio<OrderDetail>()
            .Consultar()
            .AnyAsync(detalle => detalle.ProductId == id, cancellationToken);

        if (apareceEnPedidos)
        {
            return ResultadoOperacion.Fallido(
                "No se puede eliminar un producto que pertenece al historial de pedidos.");
        }

        repositorio.Eliminar(entidad);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        Log.Information("Producto eliminado: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion.Correcto("Producto eliminado correctamente.");
    }

    private ProductoDto Mapear(Product producto, string nombreCategoria)
    {
        return new ProductoDto
        {
            Id = producto.Id,
            Name = producto.Name,
            Price = producto.Price,
            Stock = producto.Stock,
            CategoryId = producto.CategoryId,
            CategoryName = nombreCategoria,
            StockBajo = producto.Stock < _opcionesInventario.UmbralExistenciaBajo
        };
    }

    private string? CrearAdvertenciaStock(Product producto)
    {
        if (producto.Stock >= _opcionesInventario.UmbralExistenciaBajo)
        {
            return null;
        }

        return $"La existencia de {producto.Name} quedó en {producto.Stock}, " +
               $"por debajo del umbral de {_opcionesInventario.UmbralExistenciaBajo}.";
    }
}
