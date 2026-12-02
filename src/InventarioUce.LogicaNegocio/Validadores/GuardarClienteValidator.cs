using FluentValidation;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Validadores;

public sealed class GuardarClienteValidator : AbstractValidator<GuardarClienteDto>
{
    public GuardarClienteValidator()
    {
        RuleFor(cliente => cliente.Name)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");

        RuleFor(cliente => cliente.Document)
            .NotEmpty().WithMessage("El documento del cliente es obligatorio.")
            .MaximumLength(20).WithMessage("El documento no puede superar los 20 caracteres.");

        RuleFor(cliente => cliente.Email)
            .MaximumLength(150).WithMessage("El correo no puede superar los 150 caracteres.")
            .EmailAddress().WithMessage("El correo no tiene un formato válido.")
            .When(cliente => !string.IsNullOrWhiteSpace(cliente.Email));

        RuleFor(cliente => cliente.Phone)
            .MaximumLength(20).WithMessage("El teléfono no puede superar los 20 caracteres.");

        RuleFor(cliente => cliente.Address)
            .MaximumLength(250).WithMessage("La dirección no puede superar los 250 caracteres.");
    }
}
