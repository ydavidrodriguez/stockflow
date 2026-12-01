using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using MediatR;

namespace StockFlow.Application.Features.Health;

public class GetHealthHandler : IRequestHandler<GetHealthQuery, ApiResponse<HealthStatusDto>>
{
    private readonly IDateRangeService _dateRangeService;

    public GetHealthHandler(IDateRangeService dateRangeService)
    {
        _dateRangeService = dateRangeService;
    }

    public Task<ApiResponse<HealthStatusDto>> Handle(GetHealthQuery request, CancellationToken cancellationToken)
    {
        var dto = new HealthStatusDto(
            Status: "Healthy",
            ServerTimeLocal: _dateRangeService.GetNowLocal(),
            ServerTimeUtc: DateTime.UtcNow
        );

        return Task.FromResult(ApiResponse<HealthStatusDto>.SuccessResponse(dto, "API operativa"));
    }
}

