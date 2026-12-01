using FluentValidation;

namespace StockFlow.Application.Features.Compras.Commands;

public class CrearCompraValidator : AbstractValidator<CrearCompraCommand>
{
    public CrearCompraValidator()
    {
        RuleFor(x => x.ProveedorId).NotEmpty();
        RuleFor(x => x.Lineas).NotEmpty().WithMessage("La compra debe contener al menos una línea.");
        RuleForEach(x => x.Lineas).ChildRules(linea =>
        {
            linea.RuleFor(l => l.ProductoId).NotEmpty();
            linea.RuleFor(l => l.Cantidad).GreaterThan(0);
            linea.RuleFor(l => l.CostoUnitario).GreaterThanOrEqualTo(0);
        });
    }
}

