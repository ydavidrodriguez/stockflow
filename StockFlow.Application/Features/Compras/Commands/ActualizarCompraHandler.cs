using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Common;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;
using StockFlow.Domain.Services;

namespace StockFlow.Application.Features.Compras.Commands;

public class ActualizarCompraHandler : IRequestHandler<ActualizarCompraCommand, CompraDto>
{
    private readonly ICompraRepository _compraRepository;
    private readonly ITerceroRepository _terceroRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ActualizarCompraHandler(
        ICompraRepository compraRepository,
        ITerceroRepository terceroRepository,
        IProductoRepository productoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _compraRepository = compraRepository;
        _terceroRepository = terceroRepository;
        _productoRepository = productoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CompraDto> Handle(ActualizarCompraCommand request, CancellationToken cancellationToken)
    {
        InventarioDomainService.ValidarSinProductosDuplicados(request.Lineas.Select(l => l.ProductoId));

        var compra = await _compraRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró la compra con id {request.Id}.");

        InventarioDomainService.ValidarEsBorrador(
            compra.Estado,
            $"No se puede editar la compra {compra.Numero} porque está en estado {compra.Estado}.");

        var proveedor = await _terceroRepository.GetByIdAsync(request.ProveedorId, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el proveedor con id {request.ProveedorId}.");

        if (!proveedor.Activo)
            throw new BusinessRuleException($"El proveedor '{proveedor.Nombre}' está inactivo.");

        if (proveedor.Tipo is not (TipoTercero.Proveedor or TipoTercero.Ambos))
            throw new BusinessRuleException($"El tercero '{proveedor.Nombre}' no tiene rol de Proveedor.");

        var productoIds = request.Lineas.Select(l => l.ProductoId).ToList();
        var productos = await _productoRepository.GetByIdsAsync(productoIds, cancellationToken);
        var productosPorId = productos.ToDictionary(p => p.Id);

        foreach (var linea in request.Lineas)
        {
            if (!productosPorId.TryGetValue(linea.ProductoId, out var producto))
                throw new NotFoundException($"No se encontró el producto con id {linea.ProductoId}.");

            if (!producto.Activo)
                throw new BusinessRuleException($"El producto '{producto.Sku} - {producto.Nombre}' está inactivo.");
        }

        compra.ProveedorId = proveedor.Id;
        compra.Proveedor = proveedor;
        compra.Detalles.Clear();

        foreach (var linea in request.Lineas)
        {
            var cantidad = Redondeo.Cantidad(linea.Cantidad);
            var costo = Redondeo.Costo(linea.CostoUnitario);
            compra.Detalles.Add(new CompraDetalle
            {
                Id = Guid.NewGuid(),
                CompraId = compra.Id,
                ProductoId = linea.ProductoId,
                Producto = productosPorId[linea.ProductoId],
                Cantidad = cantidad,
                CostoUnitario = costo,
                Subtotal = Redondeo.Total(cantidad * costo)
            });
        }

        compra.Total = Redondeo.Total(compra.Detalles.Sum(d => d.Subtotal));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CompraDto>(compra);
    }
}

