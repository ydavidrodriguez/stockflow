using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Ventas.Commands;

public record ActualizarVentaCommand(
    Guid Id,
    Guid ClienteId,
    List<LineaVentaDto> Lineas) : IRequest<VentaDto>;

