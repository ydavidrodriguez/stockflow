using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Compras.Commands;

public record ActualizarCompraCommand(
    Guid Id,
    Guid ProveedorId,
    List<LineaCompraDto> Lineas) : IRequest<CompraDto>;

