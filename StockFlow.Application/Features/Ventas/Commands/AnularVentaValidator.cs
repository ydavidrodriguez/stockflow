using FluentValidation;

namespace StockFlow.Application.Features.Ventas.Commands;

public class AnularVentaValidator : AbstractValidator<AnularVentaCommand>
{
    public AnularVentaValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Motivo).NotEmpty().WithMessage("El motivo de anulación es obligatorio.");
    }
}

