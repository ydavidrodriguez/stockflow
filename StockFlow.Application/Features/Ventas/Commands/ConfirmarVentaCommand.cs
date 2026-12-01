using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Ventas.Commands;

public record ConfirmarVentaCommand(Guid Id) : IRequest<VentaDto>;

