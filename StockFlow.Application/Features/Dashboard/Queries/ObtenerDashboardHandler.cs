using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;

namespace StockFlow.Application.Features.Dashboard.Queries;

public class ObtenerDashboardHandler : IRequestHandler<ObtenerDashboardQuery, DashboardDto>
{
    private readonly IDashboardQueryService _dashboardQueryService;

    public ObtenerDashboardHandler(IDashboardQueryService dashboardQueryService)
    {
        _dashboardQueryService = dashboardQueryService;
    }

    public Task<DashboardDto> Handle(ObtenerDashboardQuery request, CancellationToken cancellationToken)
    {
        return _dashboardQueryService.ObtenerResumenAsync(request.Desde, request.Hasta, cancellationToken);
    }
}

