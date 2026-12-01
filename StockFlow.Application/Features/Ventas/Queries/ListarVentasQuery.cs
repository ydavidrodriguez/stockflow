using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Features.Ventas.Queries;

public record ListarVentasQuery(
    EstadoDocumento? Estado = null,
    Guid? ClienteId = null) : IRequest<IReadOnlyList<VentaDto>>;

