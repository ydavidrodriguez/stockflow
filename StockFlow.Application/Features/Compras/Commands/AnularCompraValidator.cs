using FluentValidation;

namespace StockFlow.Application.Features.Compras.Commands;

public class AnularCompraValidator : AbstractValidator<AnularCompraCommand>
{
    public AnularCompraValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Motivo).NotEmpty().WithMessage("El motivo de anulación es obligatorio.");
    }
}

