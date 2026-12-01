using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Repository;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Producto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Productos.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Producto>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return [];

        return await _context.Productos
            .Where(p => idList.Contains(p.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Producto>> GetByIdsForUpdateAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var orderedIds = ids.Distinct().OrderBy(id => id).ToArray();
        if (orderedIds.Length == 0) return [];

        return await _context.Productos
            .FromSqlInterpolated($"SELECT * FROM producto WHERE id = ANY({orderedIds}) ORDER BY id FOR UPDATE")
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsBySkuAsync(string sku, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = sku.Trim().ToUpperInvariant();
        return _context.Productos.AnyAsync(
            p => p.Sku == normalized && (!excludeId.HasValue || p.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Producto>> ListAsync(
        string? busqueda = null,
        bool? soloActivos = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Productos.AsNoTracking().AsQueryable();

        if (soloActivos.HasValue)
            query = query.Where(p => p.Activo == soloActivos.Value);

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var term = $"%{busqueda.Trim()}%";
            query = query.Where(p => EF.Functions.ILike(p.Sku, term) || EF.Functions.ILike(p.Nombre, term));
        }

        return await query
            .OrderBy(p => p.Nombre)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        return _context.Productos.AddAsync(producto, cancellationToken).AsTask();
    }
}

