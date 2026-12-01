using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Terceros.Queries;

public record ObtenerTerceroPorIdQuery(Guid Id) : IRequest<TerceroDto>;

