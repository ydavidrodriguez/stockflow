using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Terceros.Commands;

public record CambiarEstadoTerceroCommand(Guid Id, bool Activo) : IRequest<TerceroDto>;

