using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Ventas.Queries;

public record ObtenerVentaPorIdQuery(Guid Id) : IRequest<VentaDto>;

