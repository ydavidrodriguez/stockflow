using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Repository;

public class CompraRepository : ICompraRepository
{
    private readonly AppDbContext _context;

    public CompraRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Compra?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Compras
            .Include(c => c.Proveedor)
            .Include(c => c.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Compra?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var compra = await _context.Compras
            .FromSqlInterpolated($"SELECT * FROM compra WHERE id = {id} FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken);

        if (compra is null) return null;

        await _context.Entry(compra).Collection(c => c.Detalles).LoadAsync(cancellationToken);
        await _context.Entry(compra).Reference(c => c.Proveedor).LoadAsync(cancellationToken);

        return compra;
    }

    public async Task<IReadOnlyList<Compra>> ListAsync(
        EstadoDocumento? estado = null,
        Guid? proveedorId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Compras
            .AsNoTracking()
            .Include(c => c.Proveedor)
            .Include(c => c.Detalles)
                .ThenInclude(d => d.Producto)
            .AsQueryable();

        if (estado.HasValue)
            query = query.Where(c => c.Estado == estado.Value);

        if (proveedorId.HasValue)
            query = query.Where(c => c.ProveedorId == proveedorId.Value);

        return await query
            .OrderByDescending(c => c.FechaCreacion)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(Compra compra, CancellationToken cancellationToken = default)
    {
        return _context.Compras.AddAsync(compra, cancellationToken).AsTask();
    }

    public void Remove(Compra compra)
    {
        _context.Compras.Remove(compra);
    }
}

