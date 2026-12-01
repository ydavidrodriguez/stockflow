using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Ventas.Commands;

public record AnularVentaCommand(Guid Id, string Motivo) : IRequest<VentaDto>;

