using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Productos.Commands;

public record CambiarEstadoProductoCommand(Guid Id, bool Activo) : IRequest<ProductoDto>;

