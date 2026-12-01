using MediatR;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;
using StockFlow.Domain.Services;

namespace StockFlow.Application.Features.Ventas.Commands;

public class EliminarVentaHandler : IRequestHandler<EliminarVentaCommand, Unit>
{
    private readonly IVentaRepository _ventaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EliminarVentaHandler(IVentaRepository ventaRepository, IUnitOfWork unitOfWork)
    {
        _ventaRepository = ventaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(EliminarVentaCommand request, CancellationToken cancellationToken)
    {
        var venta = await _ventaRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró la venta con id {request.Id}.");

        InventarioDomainService.ValidarEsBorrador(
            venta.Estado,
            $"No se puede eliminar la venta {venta.Numero} porque está en estado {venta.Estado}.");

        _ventaRepository.Remove(venta);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

