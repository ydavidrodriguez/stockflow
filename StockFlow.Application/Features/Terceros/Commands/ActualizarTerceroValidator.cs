using FluentValidation;

namespace StockFlow.Application.Features.Terceros.Commands;

public class ActualizarTerceroValidator : AbstractValidator<ActualizarTerceroCommand>
{
    public ActualizarTerceroValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Documento).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Tipo).IsInEnum();
    }
}

