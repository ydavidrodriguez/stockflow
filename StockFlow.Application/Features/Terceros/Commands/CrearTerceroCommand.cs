using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Features.Terceros.Commands;

public record CrearTerceroCommand(
    string Documento,
    string Nombre,
    TipoTercero Tipo) : IRequest<TerceroDto>;

