using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Common;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Productos.Commands;

public class CrearProductoHandler : IRequestHandler<CrearProductoCommand, ProductoDto>
{
    private readonly IProductoRepository _productoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CrearProductoHandler(
        IProductoRepository productoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _productoRepository = productoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ProductoDto> Handle(CrearProductoCommand request, CancellationToken cancellationToken)
    {
        var skuNormalizado = request.Sku.Trim().ToUpperInvariant();
        if (await _productoRepository.ExistsBySkuAsync(skuNormalizado, null, cancellationToken))
            throw new ConflictException($"Ya existe un producto con el SKU '{skuNormalizado}'.");

        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Sku = skuNormalizado,
            Nombre = request.Nombre.Trim(),
            PrecioVenta = Redondeo.Total(request.PrecioVenta),
            CostoPromedio = 0m,
            StockActual = 0m,
            StockMinimo = Redondeo.Cantidad(request.StockMinimo),
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        await _productoRepository.AddAsync(producto, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductoDto>(producto);
    }
}

