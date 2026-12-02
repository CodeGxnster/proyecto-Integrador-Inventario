using FluentValidation;
using InventarioUce.AccesoDatos.Contratos;
using InventarioUce.Comun.Resultados;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Dtos;
using InventarioUce.Entidades.Usuarios;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace InventarioUce.LogicaNegocio.Servicios;

public sealed class ServicioAutenticacion : IServicioAutenticacion
{
    private readonly IValidator<SolicitudLoginDto> _validador;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IHashContrasena _hashContrasena;
    private readonly ISesionActual _sesionActual;

    public ServicioAutenticacion(
        IValidator<SolicitudLoginDto> validador,
        IUnidadDeTrabajo unidadDeTrabajo,
        IHashContrasena hashContrasena,
        ISesionActual sesionActual)
    {
        _validador = validador;
        _unidadDeTrabajo = unidadDeTrabajo;
        _hashContrasena = hashContrasena;
        _sesionActual = sesionActual;
    }

    public async Task<ResultadoOperacion<UsuarioSesion>> IniciarSesionAsync(
        SolicitudLoginDto solicitud,
        CancellationToken cancellationToken = default)
    {
        if (solicitud is null)
        {
            return ResultadoOperacion<UsuarioSesion>.Fallido(
                "Debe indicar el usuario y la contraseña.");
        }

        var validacion = await _validador.ValidateAsync(solicitud, cancellationToken);

        if (!validacion.IsValid)
        {
            var errores = validacion.Errors
                .Select(error => error.ErrorMessage)
                .ToList();

            return ResultadoOperacion<UsuarioSesion>.Fallido(
                "Revise los datos de acceso.",
                errores);
        }

        var username = solicitud.Username.Trim();
        var usernameNormalizado = username.ToUpperInvariant();

        var usuario = await _unidadDeTrabajo
            .Repositorio<User>()
            .Consultar()
            .FirstOrDefaultAsync(
                candidato => candidato.Username.ToUpper() == usernameNormalizado,
                cancellationToken);

        if (usuario is null)
        {
            Log.Warning("Intento de inicio de sesión con un usuario inexistente: {Username}", username);
            return ResultadoOperacion<UsuarioSesion>.Fallido(
                "Usuario o contraseña incorrectos.");
        }

        if (!usuario.IsActive)
        {
            Log.Warning("Intento de inicio de sesión con la cuenta inactiva: {Username}", username);
            return ResultadoOperacion<UsuarioSesion>.Fallido(
                "La cuenta está inactiva. Contacte al administrador del sistema.");
        }

        if (!_hashContrasena.Verificar(solicitud.Password, usuario.PasswordHash))
        {
            Log.Warning("Contraseña incorrecta para el usuario: {Username}", username);
            return ResultadoOperacion<UsuarioSesion>.Fallido(
                "Usuario o contraseña incorrectos.");
        }

        var sesion = new UsuarioSesion(
            usuario.Id,
            usuario.Username,
            usuario.FullName,
            usuario.Role);

        _sesionActual.IniciarSesion(sesion);
        Log.Information("Inicio de sesión exitoso para {Username}", usuario.Username);

        return ResultadoOperacion<UsuarioSesion>.Correcto(
            sesion,
            $"Bienvenido, {usuario.FullName}.");
    }

    public void CerrarSesion()
    {
        var usuario = _sesionActual.Usuario;

        if (usuario is not null)
        {
            Log.Information("Cierre de sesión de {Username}", usuario.Username);
        }

        _sesionActual.CerrarSesion();
    }
}
