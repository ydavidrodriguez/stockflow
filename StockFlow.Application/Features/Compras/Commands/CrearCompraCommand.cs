using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Compras.Commands;

public record CrearCompraCommand(
    Guid ProveedorId,
    List<LineaCompraDto> Lineas) : IRequest<CompraDto>;

