using MediatR;

namespace StockFlow.Application.Features.Compras.Commands;

public record EliminarCompraCommand(Guid Id) : IRequest<Unit>;

