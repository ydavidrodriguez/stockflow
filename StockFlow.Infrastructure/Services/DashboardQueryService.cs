using Microsoft.EntityFrameworkCore;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Common;
using StockFlow.Domain.Enums;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Services;

public class DashboardQueryService : IDashboardQueryService
{
    private readonly AppDbContext _context;

    public DashboardQueryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> ObtenerResumenAsync(
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var productosStats = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Activo)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                TotalActivos = g.Count(),
                Valorizacion = g.Sum(p => p.StockActual * p.CostoPromedio),
                BajoMinimo = g.Count(p => p.StockActual <= p.StockMinimo)
            })
            .FirstOrDefaultAsync(cancellationToken);

        var comprasQuery = _context.Compras
            .AsNoTracking()
            .Where(c => c.Estado == EstadoDocumento.Confirmada);

        var ventasQuery = _context.Ventas
            .AsNoTracking()
            .Where(v => v.Estado == EstadoDocumento.Confirmada);

        if (desde.HasValue)
        {
            comprasQuery = comprasQuery.Where(c => c.FechaConfirmacion >= desde.Value);
            ventasQuery = ventasQuery.Where(v => v.FechaConfirmacion >= desde.Value);
        }

        if (hasta.HasValue)
        {
            comprasQuery = comprasQuery.Where(c => c.FechaConfirmacion <= hasta.Value);
            ventasQuery = ventasQuery.Where(v => v.FechaConfirmacion <= hasta.Value);
        }

        var comprasStats = await comprasQuery
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Cantidad = g.Count(),
                Total = g.Sum(c => c.Total)
            })
            .FirstOrDefaultAsync(cancellationToken);

        var ventasStats = await ventasQuery
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Cantidad = g.Count(),
                Total = g.Sum(v => v.Total),
                CostoTotal = g.Sum(v => v.CostoTotal)
            })
            .FirstOrDefaultAsync(cancellationToken);

        var alertas = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Activo && p.StockActual <= p.StockMinimo)
            .OrderBy(p => p.StockActual)
            .Select(p => new AlertaStockBajoDto
            {
                ProductoId = p.Id,
                Sku = p.Sku,
                Nombre = p.Nombre,
                StockActual = p.StockActual,
                StockMinimo = p.StockMinimo
            })
            .ToListAsync(cancellationToken);

        var totalVentas = Redondeo.Total(ventasStats?.Total ?? 0m);
        var costoVentas = Redondeo.Total(ventasStats?.CostoTotal ?? 0m);

        return new DashboardDto
        {
            ValorizacionInventario = Redondeo.Total(productosStats?.Valorizacion ?? 0m),
            TotalProductosActivos = productosStats?.TotalActivos ?? 0,
            ProductosBajoStockMinimo = productosStats?.BajoMinimo ?? 0,
            TotalComprasConfirmadas = Redondeo.Total(comprasStats?.Total ?? 0m),
            CantidadComprasConfirmadas = comprasStats?.Cantidad ?? 0,
            TotalVentasConfirmadas = totalVentas,
            CostoTotalVentasConfirmadas = costoVentas,
            MargenBruto = Redondeo.Total(totalVentas - costoVentas),
            CantidadVentasConfirmadas = ventasStats?.Cantidad ?? 0,
            AlertasStockBajo = alertas
        };
    }
}

