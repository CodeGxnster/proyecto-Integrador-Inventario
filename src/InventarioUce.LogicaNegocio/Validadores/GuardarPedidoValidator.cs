using FluentValidation;
using InventarioUce.Entidades.Dtos;

namespace InventarioUce.LogicaNegocio.Validadores;

public sealed class GuardarPedidoValidator : AbstractValidator<GuardarPedidoDto>
{
    public GuardarPedidoValidator()
    {
        RuleFor(pedido => pedido.CustomerId)
            .GreaterThan(0).WithMessage("Debe seleccionar un cliente válido.");

        RuleFor(pedido => pedido.OrderDate)
            .NotEqual(default(DateTime)).WithMessage("Debe indicar la fecha del pedido.");

        RuleFor(pedido => pedido.Lineas)
            .NotNull().WithMessage("El pedido debe tener al menos una línea.")
            .Must(lineas => lineas is not null && lineas.Count > 0)
            .WithMessage("El pedido debe tener al menos una línea.")
            .Must(lineas => lineas is null || lineas
                .GroupBy(linea => linea.ProductId)
                .All(grupo => grupo.Count() == 1))
            .WithMessage("No se permiten líneas repetidas del mismo producto. Consolide la cantidad en una sola línea.");

        RuleForEach(pedido => pedido.Lineas)
            .ChildRules(linea =>
            {
                linea.RuleFor(item => item.ProductId)
                    .GreaterThan(0).WithMessage("Debe seleccionar un producto válido.");

                linea.RuleFor(item => item.Quantity)
                    .GreaterThan(0).WithMessage("La cantidad debe ser mayor que cero.");
            });
    }
}
