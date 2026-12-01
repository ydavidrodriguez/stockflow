using MediatR;
using StockFlow.Application.DTOs;

namespace StockFlow.Application.Features.Dashboard.Queries;

public record ObtenerDashboardQuery(
    DateTime? Desde = null,
    DateTime? Hasta = null) : IRequest<DashboardDto>;

