using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Productos.Commands;

public class CambiarEstadoProductoHandler : IRequestHandler<CambiarEstadoProductoCommand, ProductoDto>
{
    private readonly IProductoRepository _productoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CambiarEstadoProductoHandler(
        IProductoRepository productoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _productoRepository = productoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ProductoDto> Handle(CambiarEstadoProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = await _productoRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el producto con id {request.Id}.");

        producto.Activo = request.Activo;
        producto.FechaActualizacion = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductoDto>(producto);
    }
}

