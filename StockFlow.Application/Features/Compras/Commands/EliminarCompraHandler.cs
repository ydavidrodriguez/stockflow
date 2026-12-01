using MediatR;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;
using StockFlow.Domain.Services;

namespace StockFlow.Application.Features.Compras.Commands;

public class EliminarCompraHandler : IRequestHandler<EliminarCompraCommand, Unit>
{
    private readonly ICompraRepository _compraRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EliminarCompraHandler(ICompraRepository compraRepository, IUnitOfWork unitOfWork)
    {
        _compraRepository = compraRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(EliminarCompraCommand request, CancellationToken cancellationToken)
    {
        var compra = await _compraRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró la compra con id {request.Id}.");

        InventarioDomainService.ValidarEsBorrador(
            compra.Estado,
            $"No se puede eliminar la compra {compra.Numero} porque está en estado {compra.Estado}.");

        _compraRepository.Remove(compra);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

