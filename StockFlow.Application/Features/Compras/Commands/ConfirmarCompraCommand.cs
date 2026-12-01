using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Compras.Commands;

public record ConfirmarCompraCommand(Guid Id) : IRequest<CompraDto>;

