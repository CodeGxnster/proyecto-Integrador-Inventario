using FluentValidation;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Validadores;

public sealed class GuardarProductoValidator : AbstractValidator<GuardarProductoDto>
{
    public GuardarProductoValidator()
    {
        RuleFor(producto => producto.Name)
            .NotEmpty().WithMessage("El nombre del producto es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del producto no puede superar los 150 caracteres.");

        RuleFor(producto => producto.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor que cero.");

        RuleFor(producto => producto.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("La existencia no puede ser negativa.");

        RuleFor(producto => producto.CategoryId)
            .GreaterThan(0).WithMessage("Debe seleccionar una categoría válida.");
    }
}
