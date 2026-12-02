using FluentValidation;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Validadores;

public sealed class GuardarCategoriaValidator : AbstractValidator<GuardarCategoriaDto>
{
    public GuardarCategoriaValidator()
    {
        RuleFor(categoria => categoria.Name)
            .Must(nombre => !string.IsNullOrWhiteSpace(nombre))
            .WithMessage("El nombre de la categoría es obligatorio.")
            .MaximumLength(100)
            .WithMessage("El nombre de la categoría no puede superar los 100 caracteres.");
    }
}
