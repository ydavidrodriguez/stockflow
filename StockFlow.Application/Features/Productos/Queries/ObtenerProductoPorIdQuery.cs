using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Productos.Queries;

public record ObtenerProductoPorIdQuery(Guid Id) : IRequest<ProductoDto>;

