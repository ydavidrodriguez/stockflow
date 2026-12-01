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

public class ActualizarVentaHandler : IRequestHandler<ActualizarVentaCommand, VentaDto>
{
    private readonly IVentaRepository _ventaRepository;
    private readonly ITerceroRepository _terceroRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ActualizarVentaHandler(
        IVentaRepository ventaRepository,
        ITerceroRepository terceroRepository,
        IProductoRepository productoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _ventaRepository = ventaRepository;
        _terceroRepository = terceroRepository;
        _productoRepository = productoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<VentaDto> Handle(ActualizarVentaCommand request, CancellationToken cancellationToken)
    {
        InventarioDomainService.ValidarSinProductosDuplicados(request.Lineas.Select(l => l.ProductoId));

        var venta = await _ventaRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró la venta con id {request.Id}.");

        InventarioDomainService.ValidarEsBorrador(
            venta.Estado,
            $"No se puede editar la venta {venta.Numero} porque está en estado {venta.Estado}.");

        var cliente = await _terceroRepository.GetByIdAsync(request.ClienteId, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el cliente con id {request.ClienteId}.");

        if (!cliente.Activo)
            throw new BusinessRuleException($"El cliente '{cliente.Nombre}' está inactivo.");

        if (cliente.Tipo is not (TipoTercero.Cliente or TipoTercero.Ambos))
            throw new BusinessRuleException($"El tercero '{cliente.Nombre}' no tiene rol de Cliente.");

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

        venta.ClienteId = cliente.Id;
        venta.Cliente = cliente;
        venta.Detalles.Clear();

        foreach (var linea in request.Lineas)
        {
            var cantidad = Redondeo.Cantidad(linea.Cantidad);
            var precio = Redondeo.Total(linea.PrecioUnitario);
            venta.Detalles.Add(new VentaDetalle
            {
                Id = Guid.NewGuid(),
                VentaId = venta.Id,
                ProductoId = linea.ProductoId,
                Producto = productosPorId[linea.ProductoId],
                Cantidad = cantidad,
                PrecioUnitario = precio,
                CostoUnitarioSnapshot = 0m,
                Subtotal = Redondeo.Total(cantidad * precio)
            });
        }

        venta.Total = Redondeo.Total(venta.Detalles.Sum(d => d.Subtotal));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<VentaDto>(venta);
    }
}

