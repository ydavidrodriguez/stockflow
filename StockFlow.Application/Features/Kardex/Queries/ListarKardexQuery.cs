using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Features.Kardex.Queries;

public record ListarKardexQuery(
    Guid? ProductoId = null,
    DateTime? Desde = null,
    DateTime? Hasta = null,
    TipoMovimiento? Tipo = null) : IRequest<IReadOnlyList<MovimientoInventarioDto>>;

