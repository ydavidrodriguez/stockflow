using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Features.Terceros.Queries;

public record ListarTercerosQuery(
    string? Busqueda = null,
    TipoTercero? Tipo = null,
    bool? SoloActivos = null) : IRequest<IReadOnlyList<TerceroDto>>;

