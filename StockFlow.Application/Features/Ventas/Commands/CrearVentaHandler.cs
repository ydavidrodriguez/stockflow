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

public class CrearVentaHandler : IRequestHandler<CrearVentaCommand, VentaDto>
{
    private readonly IVentaRepository _ventaRepository;
    private readonly ITerceroRepository _terceroRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly ISecuenciaDocumentoService _secuenciaService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CrearVentaHandler(
        IVentaRepository ventaRepository,
        ITerceroRepository terceroRepository,
        IProductoRepository productoRepository,
        ISecuenciaDocumentoService secuenciaService,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _ventaRepository = ventaRepository;
        _terceroRepository = terceroRepository;
        _productoRepository = productoRepository;
        _secuenciaService = secuenciaService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<VentaDto> Handle(CrearVentaCommand request, CancellationToken cancellationToken)
    {
        InventarioDomainService.ValidarSinProductosDuplicados(request.Lineas.Select(l => l.ProductoId));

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

        var numero = await _secuenciaService.ObtenerSiguienteNumeroVentaAsync(cancellationToken);
        var ventaId = Guid.NewGuid();

        var detalles = request.Lineas.Select(l =>
        {
            var cantidad = Redondeo.Cantidad(l.Cantidad);
            var precio = Redondeo.Total(l.PrecioUnitario);
            return new VentaDetalle
            {
                Id = Guid.NewGuid(),
                VentaId = ventaId,
                ProductoId = l.ProductoId,
                Producto = productosPorId[l.ProductoId],
                Cantidad = cantidad,
                PrecioUnitario = precio,
                CostoUnitarioSnapshot = 0m,
                Subtotal = Redondeo.Total(cantidad * precio)
            };
        }).ToList();

        var venta = new Venta
        {
            Id = ventaId,
            Numero = numero,
            ClienteId = cliente.Id,
            Cliente = cliente,
            Estado = EstadoDocumento.Borrador,
            Total = Redondeo.Total(detalles.Sum(d => d.Subtotal)),
            CostoTotal = 0m,
            FechaCreacion = DateTime.UtcNow,
            Detalles = detalles
        };

        await _ventaRepository.AddAsync(venta, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<VentaDto>(venta);
    }
}

