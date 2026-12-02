using FluentValidation;
using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.Comun.Resultados;
using InventarioUce.Entidades.Clientes;
using InventarioUce.Entidades.Dtos;
using InventarioUce.Entidades.Pedidos;
using InventarioUce.LogicaNegocio.Seguridad;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace InventarioUce.LogicaNegocio.Servicios;

public sealed class ServicioClientes : IServicioClientes
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IValidator<GuardarClienteDto> _validador;
    private readonly IValidadorPermisos _validadorPermisos;

    public ServicioClientes(
        IUnidadDeTrabajo unidadDeTrabajo,
        IValidator<GuardarClienteDto> validador,
        IValidadorPermisos validadorPermisos)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _validador = validador;
        _validadorPermisos = validadorPermisos;
    }

    public async Task<IReadOnlyList<ClienteDto>> ListarAsync(
        string? textoBusqueda = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        var consulta = _unidadDeTrabajo
            .Repositorio<Customer>()
            .Consultar()
            .AsNoTracking()
            .AsQueryable();

        if (soloActivos)
        {
            consulta = consulta.Where(cliente => cliente.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(textoBusqueda))
        {
            var texto = textoBusqueda.Trim();
            consulta = consulta.Where(cliente =>
                cliente.Name.Contains(texto) ||
                cliente.Document.Contains(texto));
        }

        return await consulta
            .OrderBy(cliente => cliente.Name)
            .Select(cliente => new ClienteDto
            {
                Id = cliente.Id,
                Name = cliente.Name,
                Document = cliente.Document,
                Email = cliente.Email,
                Phone = cliente.Phone,
                Address = cliente.Address,
                IsActive = cliente.IsActive,
                TienePedidos = cliente.Orders.Any()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ClienteDto?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        return await _unidadDeTrabajo
            .Repositorio<Customer>()
            .Consultar()
            .AsNoTracking()
            .Where(cliente => cliente.Id == id)
            .Select(cliente => new ClienteDto
            {
                Id = cliente.Id,
                Name = cliente.Name,
                Document = cliente.Document,
                Email = cliente.Email,
                Phone = cliente.Phone,
                Address = cliente.Address,
                IsActive = cliente.IsActive,
                TienePedidos = cliente.Orders.Any()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ResultadoOperacion<ClienteDto>> CrearAsync(
        GuardarClienteDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        var validacion = await _validador.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<ClienteDto>.Fallido(
                "Revise los datos del cliente.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var nombre = dto.Name.Trim();
        var documento = dto.Document.Trim();
        var clientes = await _unidadDeTrabajo
            .Repositorio<Customer>()
            .Consultar()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (clientes.Any(cliente =>
                string.Equals(cliente.Document.Trim(), documento, StringComparison.OrdinalIgnoreCase)))
        {
            return ResultadoOperacion<ClienteDto>.Fallido(
                "Ya existe un cliente con ese documento.");
        }

        var entidad = new Customer
        {
            Name = nombre,
            Document = documento,
            Email = Limpiar(dto.Email),
            Phone = Limpiar(dto.Phone),
            Address = Limpiar(dto.Address),
            IsActive = true
        };

        await _unidadDeTrabajo.Repositorio<Customer>().AgregarAsync(entidad, cancellationToken);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        Log.Information("Cliente creado: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion<ClienteDto>.Correcto(
            Mapear(entidad, false),
            "Cliente creado correctamente.");
    }

    public async Task<ResultadoOperacion<ClienteDto>> ActualizarAsync(
        GuardarClienteDto dto,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        var validacion = await _validador.ValidateAsync(dto, cancellationToken);

        if (!validacion.IsValid)
        {
            return ResultadoOperacion<ClienteDto>.Fallido(
                "Revise los datos del cliente.",
                validacion.Errors.Select(error => error.ErrorMessage));
        }

        var repositorio = _unidadDeTrabajo.Repositorio<Customer>();
        var entidad = await repositorio.ObtenerPorIdAsync(dto.Id, cancellationToken);

        if (entidad is null)
        {
            return ResultadoOperacion<ClienteDto>.Fallido(
                "El cliente indicado no existe.");
        }

        var documento = dto.Document.Trim();
        var clientes = await repositorio
            .Consultar()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (clientes.Any(cliente =>
                cliente.Id != dto.Id &&
                string.Equals(cliente.Document.Trim(), documento, StringComparison.OrdinalIgnoreCase)))
        {
            return ResultadoOperacion<ClienteDto>.Fallido(
                "Ya existe otro cliente con ese documento.");
        }

        entidad.Name = dto.Name.Trim();
        entidad.Document = documento;
        entidad.Email = Limpiar(dto.Email);
        entidad.Phone = Limpiar(dto.Phone);
        entidad.Address = Limpiar(dto.Address);
        entidad.IsActive = dto.IsActive;

        repositorio.Actualizar(entidad);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        var tienePedidos = await _unidadDeTrabajo
            .Repositorio<Order>()
            .Consultar()
            .AnyAsync(pedido => pedido.CustomerId == entidad.Id, cancellationToken);

        Log.Information("Cliente actualizado: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion<ClienteDto>.Correcto(
            Mapear(entidad, tienePedidos),
            "Cliente actualizado correctamente.");
    }

    public async Task<ResultadoOperacion> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        _validadorPermisos.ExigirSesionActiva();

        var repositorio = _unidadDeTrabajo.Repositorio<Customer>();
        var entidad = await repositorio.ObtenerPorIdAsync(id, cancellationToken);

        if (entidad is null)
        {
            return ResultadoOperacion.Fallido("El cliente indicado no existe.");
        }

        var tienePedidos = await _unidadDeTrabajo
            .Repositorio<Order>()
            .Consultar()
            .AnyAsync(pedido => pedido.CustomerId == id, cancellationToken);

        if (tienePedidos)
        {
            entidad.IsActive = false;
            repositorio.Actualizar(entidad);
            await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

            Log.Information("Cliente desactivado por tener historial de pedidos: {Nombre}", entidad.Name);

            return ResultadoOperacion.Correcto(
                "El cliente tiene historial de pedidos, por lo que fue desactivado en lugar de eliminarse.");
        }

        repositorio.Eliminar(entidad);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        Log.Information("Cliente eliminado: {Nombre} con Id {Id}", entidad.Name, entidad.Id);

        return ResultadoOperacion.Correcto("Cliente eliminado correctamente.");
    }

    private static ClienteDto Mapear(Customer cliente, bool tienePedidos)
    {
        return new ClienteDto
        {
            Id = cliente.Id,
            Name = cliente.Name,
            Document = cliente.Document,
            Email = cliente.Email,
            Phone = cliente.Phone,
            Address = cliente.Address,
            IsActive = cliente.IsActive,
            TienePedidos = tienePedidos
        };
    }

    private static string? Limpiar(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}
