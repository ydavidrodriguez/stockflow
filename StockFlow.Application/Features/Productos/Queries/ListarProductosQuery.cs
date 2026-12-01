using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Productos.Queries;

public record ListarProductosQuery(string? Busqueda = null, bool? SoloActivos = null) : IRequest<IReadOnlyList<ProductoDto>>;

