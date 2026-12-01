using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Repository;

public class KardexRepository : IKardexRepository
{
    private readonly AppDbContext _context;

    public KardexRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task AddRangeAsync(IEnumerable<MovimientoInventario> movimientos, CancellationToken cancellationToken = default)
    {
        return _context.MovimientosInventario.AddRangeAsync(movimientos, cancellationToken);
    }

    public async Task<IReadOnlyList<MovimientoInventario>> ListAsync(
        Guid? productoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        TipoMovimiento? tipo = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Producto)
            .AsQueryable();

        if (productoId.HasValue)
            query = query.Where(m => m.ProductoId == productoId.Value);

        if (desde.HasValue)
            query = query.Where(m => m.Fecha >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(m => m.Fecha <= hasta.Value);

        if (tipo.HasValue)
            query = query.Where(m => m.TipoMovimiento == tipo.Value);

        return await query
            .OrderByDescending(m => m.Fecha)
            .ToListAsync(cancellationToken);
    }
}

