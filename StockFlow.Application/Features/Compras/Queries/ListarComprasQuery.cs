using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Features.Compras.Queries;

public record ListarComprasQuery(
    EstadoDocumento? Estado = null,
    Guid? ProveedorId = null) : IRequest<IReadOnlyList<CompraDto>>;

