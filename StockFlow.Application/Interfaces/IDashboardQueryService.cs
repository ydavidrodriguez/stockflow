using StockFlow.Application.DTOs;

namespace StockFlow.Application.Interfaces;

public interface IDashboardQueryService
{
    Task<DashboardDto> ObtenerResumenAsync(DateTime? desde = null, DateTime? hasta = null, CancellationToken cancellationToken = default);
}

