using FluentValidation;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Validadores;

public sealed class SolicitudLoginValidator : AbstractValidator<SolicitudLoginDto>
{
    public SolicitudLoginValidator()
    {
        RuleFor(solicitud => solicitud.Username)
            .NotEmpty().WithMessage("El usuario es obligatorio.")
            .MaximumLength(50).WithMessage("El usuario no puede superar los 50 caracteres.");

        RuleFor(solicitud => solicitud.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.");
    }
}
