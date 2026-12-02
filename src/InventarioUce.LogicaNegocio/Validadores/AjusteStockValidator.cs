using FluentValidation;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Validadores;

public sealed class AjusteStockValidator : AbstractValidator<AjusteStockDto>
{
    public AjusteStockValidator()
    {
        RuleFor(ajuste => ajuste.ProductId)
            .GreaterThan(0).WithMessage("Debe seleccionar un producto válido.");

        RuleFor(ajuste => ajuste.NuevoStock)
            .GreaterThanOrEqualTo(0).WithMessage("La existencia no puede ser negativa.");
    }
}
