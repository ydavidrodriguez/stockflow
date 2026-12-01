using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Productos.Commands;

public record CrearProductoCommand(
    string Sku,
    string Nombre,
    decimal PrecioVenta,
    decimal StockMinimo) : IRequest<ProductoDto>;

