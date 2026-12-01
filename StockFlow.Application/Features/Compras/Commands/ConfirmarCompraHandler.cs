using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;
using StockFlow.Domain.Services;

namespace StockFlow.Application.Features.Compras.Commands;

public class ConfirmarCompraHandler : IRequestHandler<ConfirmarCompraCommand, CompraDto>
{
    private readonly ICompraRepository _compraRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IKardexRepository _kardexRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ConfirmarCompraHandler(
        ICompraRepository compraRepository,
        IProductoRepository productoRepository,
        IKardexRepository kardexRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _compraRepository = compraRepository;
        _productoRepository = productoRepository;
        _kardexRepository = kardexRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public Task<CompraDto> Handle(ConfirmarCompraCommand request, CancellationToken cancellationToken)
    {
        return _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var compra = await _compraRepository.GetByIdForUpdateAsync(request.Id, ct)
                ?? throw new NotFoundException($"No se encontró la compra con id {request.Id}.");

            InventarioDomainService.ValidarEsBorrador(
                compra.Estado,
                $"La compra {compra.Numero} ya está en estado {compra.Estado} y no puede confirmarse.");

            if (compra.Detalles.Count == 0)
                throw new BusinessRuleException("No se puede confirmar una compra sin líneas.");

            if (compra.Proveedor is null || !compra.Proveedor.Activo)
                throw new BusinessRuleException("El proveedor de la compra está inactivo.");

            var productoIds = compra.Detalles.Select(d => d.ProductoId).ToList();
            var productos = await _productoRepository.GetByIdsForUpdateAsync(productoIds, ct);
            var productosPorId = productos.ToDictionary(p => p.Id);

            var ahoraUtc = DateTime.UtcNow;
            var movimientos = new List<MovimientoInventario>(compra.Detalles.Count);

            foreach (var detalle in compra.Detalles.OrderBy(d => d.ProductoId))
            {
                if (!productosPorId.TryGetValue(detalle.ProductoId, out var producto))
                    throw new NotFoundException($"No se encontró el producto con id {detalle.ProductoId}.");

                detalle.Producto = producto;
                var movimiento = InventarioDomainService.AplicarEntradaCompra(producto, compra, detalle, ahoraUtc);
                movimientos.Add(movimiento);
            }

            compra.Estado = EstadoDocumento.Confirmada;
            compra.FechaConfirmacion = ahoraUtc;

            await _kardexRepository.AddRangeAsync(movimientos, ct);

            return _mapper.Map<CompraDto>(compra);
        }, cancellationToken);
    }
}

