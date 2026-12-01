using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Repository;

public class VentaRepository : IVentaRepository
{
    private readonly AppDbContext _context;

    public VentaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Venta?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Ventas
            .Include(v => v.Cliente)
            .Include(v => v.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<Venta?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var venta = await _context.Ventas
            .FromSqlInterpolated($"SELECT * FROM venta WHERE id = {id} FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken);

        if (venta is null) return null;

        await _context.Entry(venta).Collection(v => v.Detalles).LoadAsync(cancellationToken);
        await _context.Entry(venta).Reference(v => v.Cliente).LoadAsync(cancellationToken);

        return venta;
    }

    public async Task<IReadOnlyList<Venta>> ListAsync(
        EstadoDocumento? estado = null,
        Guid? clienteId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Ventas
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Detalles)
                .ThenInclude(d => d.Producto)
            .AsQueryable();

        if (estado.HasValue)
            query = query.Where(v => v.Estado == estado.Value);

        if (clienteId.HasValue)
            query = query.Where(v => v.ClienteId == clienteId.Value);

        return await query
            .OrderByDescending(v => v.FechaCreacion)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(Venta venta, CancellationToken cancellationToken = default)
    {
        return _context.Ventas.AddAsync(venta, cancellationToken).AsTask();
    }

    public void Remove(Venta venta)
    {
        _context.Ventas.Remove(venta);
    }
}

