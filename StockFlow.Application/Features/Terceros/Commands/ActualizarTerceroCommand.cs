using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Features.Terceros.Commands;

public record ActualizarTerceroCommand(
    Guid Id,
    string Documento,
    string Nombre,
    TipoTercero Tipo) : IRequest<TerceroDto>;

