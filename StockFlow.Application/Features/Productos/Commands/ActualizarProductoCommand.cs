using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Productos.Commands;

public record ActualizarProductoCommand(
    Guid Id,
    string Sku,
    string Nombre,
    decimal PrecioVenta,
    decimal StockMinimo) : IRequest<ProductoDto>;

