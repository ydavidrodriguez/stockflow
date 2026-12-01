using StockFlow.Application.DTOs;
using MediatR;

namespace StockFlow.Application.Features.Health;

public record GetHealthQuery : IRequest<ApiResponse<HealthStatusDto>>;

public record HealthStatusDto(string Status, DateTime ServerTimeLocal, DateTime ServerTimeUtc);

