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

public class CrearCompraHandler : IRequestHandler<CrearCompraCommand, CompraDto>
{
    private readonly ICompraRepository _compraRepository;
    private readonly ITerceroRepository _terceroRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly ISecuenciaDocumentoService _secuenciaService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CrearCompraHandler(
        ICompraRepository compraRepository,
        ITerceroRepository terceroRepository,
        IProductoRepository productoRepository,
        ISecuenciaDocumentoService secuenciaService,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _compraRepository = compraRepository;
        _terceroRepository = terceroRepository;
        _productoRepository = productoRepository;
        _secuenciaService = secuenciaService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CompraDto> Handle(CrearCompraCommand request, CancellationToken cancellationToken)
    {
        InventarioDomainService.ValidarSinProductosDuplicados(request.Lineas.Select(l => l.ProductoId));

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

        var numero = await _secuenciaService.ObtenerSiguienteNumeroCompraAsync(cancellationToken);
        var compraId = Guid.NewGuid();

        var detalles = request.Lineas.Select(l =>
        {
            var cantidad = Redondeo.Cantidad(l.Cantidad);
            var costo = Redondeo.Costo(l.CostoUnitario);
            return new CompraDetalle
            {
                Id = Guid.NewGuid(),
                CompraId = compraId,
                ProductoId = l.ProductoId,
                Producto = productosPorId[l.ProductoId],
                Cantidad = cantidad,
                CostoUnitario = costo,
                Subtotal = Redondeo.Total(cantidad * costo)
            };
        }).ToList();

        var compra = new Compra
        {
            Id = compraId,
            Numero = numero,
            ProveedorId = proveedor.Id,
            Proveedor = proveedor,
            Estado = EstadoDocumento.Borrador,
            Total = Redondeo.Total(detalles.Sum(d => d.Subtotal)),
            FechaCreacion = DateTime.UtcNow,
            Detalles = detalles
        };

        await _compraRepository.AddAsync(compra, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CompraDto>(compra);
    }
}

