using FluentValidation;

namespace StockFlow.Application.Features.Ventas.Commands;

public class ActualizarVentaValidator : AbstractValidator<ActualizarVentaCommand>
{
    public ActualizarVentaValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ClienteId).NotEmpty();
        RuleFor(x => x.Lineas).NotEmpty().WithMessage("La venta debe contener al menos una línea.");
        RuleForEach(x => x.Lineas).ChildRules(linea =>
        {
            linea.RuleFor(l => l.ProductoId).NotEmpty();
            linea.RuleFor(l => l.Cantidad).GreaterThan(0);
            linea.RuleFor(l => l.PrecioUnitario).GreaterThanOrEqualTo(0);
        });
    }
}

