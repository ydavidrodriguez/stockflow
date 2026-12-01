using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Compras.Queries;

public record ObtenerCompraPorIdQuery(Guid Id) : IRequest<CompraDto>;

