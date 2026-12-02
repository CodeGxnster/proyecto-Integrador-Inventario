using FluentValidation;
using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.Comun.Resultados;
using InventarioUce.Entidades.Categorias;
using InventarioUce.Entidades.Dtos;
using InventarioUce.Entidades.Productos;
using InventarioUce.LogicaNegocio.Seguridad;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace InventarioUce.LogicaNegocio.Servicios;

public sealed class ServicioCategorias : IServicioCategorias
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IValidator<GuardarCategoriaDto> _validador;
    private readonly IValidadorPermisos _validadorPermisos;

    public ServicioCategorias(
        IUnidadDeTrabajo unidadDeTrabajo,
        IValidator<GuardarCategoriaDto> validador,
        IValidadorPermisos validadorPermisos)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _validador = validador;
        _validadorPermisos = validadorPermisos;
    }

    public async Task<IReadOnlyList<CategoriaDto>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        return await _unidadDeTrabajo
            .Repositorio<Category>()
            .Consultar()
            .AsNoTracking()
            .OrderBy(categoria => categoria.Name)
            .Select(categoria => new CategoriaDto
            {
                Id = categoria.Id,
                Name = categoria.Name,
                CantidadProductos = categoria.Products.Count
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<CategoriaDto?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        return await _unidadDeTrabajo
            .Repositorio<Category>()
            .Consultar()
            .AsNoTracking()
            .Where(categoria => categoria.Id == id)
            .Select(categoria => new CategoriaDto
            {
                Id = categoria.Id,
                Name = categoria.Name,
                CantidadProductos = categoria.Products.Count
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ResultadoOperacion<CategoriaDto>> CrearAsync(
        GuardarCategoriaDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirAdministrador();

        var validacion = await _validador.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<CategoriaDto>.Fallido(
                "Revise los datos de la categoría.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var nombre = dto.Name.Trim();
        var categorias = await _unidadDeTrabajo
            .Repositorio<Category>()
            .ListarAsync(cancellationToken);

        if (categorias.Any(categoria =>
                string.Equals(categoria.Name.Trim(), nombre, StringComparison.OrdinalIgnoreCase)))
        {
            return ResultadoOperacion<CategoriaDto>.Fallido(
                "Ya existe una categoría con ese nombre.");
        }

        var entidad = new Category { Name = nombre };
        await _unidadDeTrabajo.Repositorio<Category>().AgregarAsync(entidad, cancellationToken);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        Log.Information("Categoría creada: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion<CategoriaDto>.Correcto(
            new CategoriaDto
            {
                Id = entidad.Id,
                Name = entidad.Name,
                CantidadProductos = 0
            },
            "Categoría creada correctamente.");
    }

    public async Task<ResultadoOperacion<CategoriaDto>> ActualizarAsync(
        GuardarCategoriaDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirAdministrador();

        var validacion = await _validador.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<CategoriaDto>.Fallido(
                "Revise los datos de la categoría.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var repositorio = _unidadDeTrabajo.Repositorio<Category>();
        var entidad = await repositorio.ObtenerPorIdAsync(dto.Id, cancellationToken);

        if (entidad is null)
        {
            return ResultadoOperacion<CategoriaDto>.Fallido(
                "La categoría indicada no existe.");
        }

        var nombre = dto.Name.Trim();
        var categorias = await repositorio.ListarAsync(cancellationToken);

        if (categorias.Any(categoria =>
                categoria.Id != dto.Id &&
                string.Equals(categoria.Name.Trim(), nombre, StringComparison.OrdinalIgnoreCase)))
        {
            return ResultadoOperacion<CategoriaDto>.Fallido(
                "Ya existe otra categoría con ese nombre.");
        }

        entidad.Name = nombre;
        repositorio.Actualizar(entidad);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        var cantidadProductos = await _unidadDeTrabajo
            .Repositorio<Product>()
            .Consultar()
            .CountAsync(producto => producto.CategoryId == entidad.Id, cancellationToken);

        Log.Information("Categoría actualizada: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion<CategoriaDto>.Correcto(
            new CategoriaDto
            {
                Id = entidad.Id,
                Name = entidad.Name,
                CantidadProductos = cantidadProductos
            },
            "Categoría actualizada correctamente.");
    }

    public async Task<ResultadoOperacion> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirAdministrador();

        var repositorio = _unidadDeTrabajo.Repositorio<Category>();
        var entidad = await repositorio.ObtenerPorIdAsync(id, cancellationToken);

        if (entidad is null)
        {
            return ResultadoOperacion.Fallido("La categoría indicada no existe.");
        }

        var tieneProductos = await _unidadDeTrabajo
            .Repositorio<Product>()
            .Consultar()
            .AnyAsync(producto => producto.CategoryId == id, cancellationToken);

        if (tieneProductos)
        {
            return ResultadoOperacion.Fallido(
                "No se puede eliminar una categoría que tiene productos asociados.");
        }

        repositorio.Eliminar(entidad);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        Log.Information("Categoría eliminada: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion.Correcto("Categoría eliminada correctamente.");
    }
}
