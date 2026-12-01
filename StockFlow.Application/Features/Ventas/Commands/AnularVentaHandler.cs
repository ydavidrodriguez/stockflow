using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;
using StockFlow.Domain.Services;

namespace StockFlow.Application.Features.Ventas.Commands;

public class AnularVentaHandler : IRequestHandler<AnularVentaCommand, VentaDto>
{
    private readonly IVentaRepository _ventaRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IKardexRepository _kardexRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AnularVentaHandler(
        IVentaRepository ventaRepository,
        IProductoRepository productoRepository,
        IKardexRepository kardexRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _ventaRepository = ventaRepository;
        _productoRepository = productoRepository;
        _kardexRepository = kardexRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public Task<VentaDto> Handle(AnularVentaCommand request, CancellationToken cancellationToken)
    {
        return _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var venta = await _ventaRepository.GetByIdForUpdateAsync(request.Id, ct)
                ?? throw new NotFoundException($"No se encontró la venta con id {request.Id}.");

            InventarioDomainService.ValidarPuedeAnularse(venta.Estado, request.Motivo, "ventas");

            var productoIds = venta.Detalles.Select(d => d.ProductoId).ToList();
            var productos = await _productoRepository.GetByIdsForUpdateAsync(productoIds, ct);
            var productosPorId = productos.ToDictionary(p => p.Id);

            var ahoraUtc = DateTime.UtcNow;
            var movimientos = new List<MovimientoInventario>(venta.Detalles.Count);

            foreach (var detalle in venta.Detalles.OrderBy(d => d.ProductoId))
            {
                if (!productosPorId.TryGetValue(detalle.ProductoId, out var producto))
                    throw new NotFoundException($"No se encontró el producto con id {detalle.ProductoId}.");

                detalle.Producto = producto;
                var movimiento = InventarioDomainService.AplicarAnulacionVenta(producto, venta, detalle, ahoraUtc);
                movimientos.Add(movimiento);
            }

            venta.Estado = EstadoDocumento.Anulada;
            venta.MotivoAnulacion = request.Motivo.Trim();

            await _kardexRepository.AddRangeAsync(movimientos, ct);

            return _mapper.Map<VentaDto>(venta);
        }, cancellationToken);
    }
}

