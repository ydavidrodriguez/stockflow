using MediatR;

namespace StockFlow.Application.Features.Ventas.Commands;

public record EliminarVentaCommand(Guid Id) : IRequest<Unit>;

