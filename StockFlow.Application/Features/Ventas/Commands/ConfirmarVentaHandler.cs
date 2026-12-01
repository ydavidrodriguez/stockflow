using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Common;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;
using StockFlow.Domain.Services;

namespace StockFlow.Application.Features.Ventas.Commands;

public class ConfirmarVentaHandler : IRequestHandler<ConfirmarVentaCommand, VentaDto>
{
    private readonly IVentaRepository _ventaRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IKardexRepository _kardexRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ConfirmarVentaHandler(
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

    public Task<VentaDto> Handle(ConfirmarVentaCommand request, CancellationToken cancellationToken)
    {
        return _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var venta = await _ventaRepository.GetByIdForUpdateAsync(request.Id, ct)
                ?? throw new NotFoundException($"No se encontró la venta con id {request.Id}.");

            InventarioDomainService.ValidarEsBorrador(
                venta.Estado,
                $"La venta {venta.Numero} ya está en estado {venta.Estado} y no puede confirmarse.");

            if (venta.Detalles.Count == 0)
                throw new BusinessRuleException("No se puede confirmar una venta sin líneas.");

            if (venta.Cliente is null || !venta.Cliente.Activo)
                throw new BusinessRuleException("El cliente de la venta está inactivo.");

            var productoIds = venta.Detalles.Select(d => d.ProductoId).ToList();
            var productos = await _productoRepository.GetByIdsForUpdateAsync(productoIds, ct);
            var productosPorId = productos.ToDictionary(p => p.Id);

            var ahoraUtc = DateTime.UtcNow;
            var movimientos = new List<MovimientoInventario>(venta.Detalles.Count);
            decimal costoTotal = 0m;

            foreach (var detalle in venta.Detalles.OrderBy(d => d.ProductoId))
            {
                if (!productosPorId.TryGetValue(detalle.ProductoId, out var producto))
                    throw new NotFoundException($"No se encontró el producto con id {detalle.ProductoId}.");

                detalle.Producto = producto;
                var movimiento = InventarioDomainService.AplicarSalidaVenta(producto, venta, detalle, ahoraUtc);
                movimientos.Add(movimiento);

                costoTotal += Redondeo.Total(detalle.Cantidad * detalle.CostoUnitarioSnapshot);
            }

            venta.CostoTotal = Redondeo.Total(costoTotal);
            venta.Estado = EstadoDocumento.Confirmada;
            venta.FechaConfirmacion = ahoraUtc;

            await _kardexRepository.AddRangeAsync(movimientos, ct);

            return _mapper.Map<VentaDto>(venta);
        }, cancellationToken);
    }
}

