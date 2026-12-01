using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Compras.Commands;

public record AnularCompraCommand(Guid Id, string Motivo) : IRequest<CompraDto>;

