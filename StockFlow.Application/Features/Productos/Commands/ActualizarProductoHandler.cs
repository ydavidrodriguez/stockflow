using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Common;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Productos.Commands;

public class ActualizarProductoHandler : IRequestHandler<ActualizarProductoCommand, ProductoDto>
{
    private readonly IProductoRepository _productoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ActualizarProductoHandler(
        IProductoRepository productoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _productoRepository = productoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ProductoDto> Handle(ActualizarProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = await _productoRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el producto con id {request.Id}.");

        var skuNormalizado = request.Sku.Trim().ToUpperInvariant();
        if (await _productoRepository.ExistsBySkuAsync(skuNormalizado, request.Id, cancellationToken))
            throw new ConflictException($"Ya existe otro producto con el SKU '{skuNormalizado}'.");

        producto.Sku = skuNormalizado;
        producto.Nombre = request.Nombre.Trim();
        producto.PrecioVenta = Redondeo.Total(request.PrecioVenta);
        producto.StockMinimo = Redondeo.Cantidad(request.StockMinimo);
        producto.FechaActualizacion = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductoDto>(producto);
    }
}

