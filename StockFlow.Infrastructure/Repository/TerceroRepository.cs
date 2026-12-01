using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Repository;

public class TerceroRepository : ITerceroRepository
{
    private readonly AppDbContext _context;

    public TerceroRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Tercero?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Terceros.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByDocumentoAsync(string documento, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = documento.Trim();
        return _context.Terceros.AnyAsync(
            t => t.Documento == normalized && (!excludeId.HasValue || t.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Tercero>> ListAsync(
        string? busqueda = null,
        TipoTercero? tipo = null,
        bool? soloActivos = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Terceros.AsNoTracking().AsQueryable();

        if (soloActivos.HasValue)
            query = query.Where(t => t.Activo == soloActivos.Value);

        if (tipo.HasValue)
        {
            query = tipo.Value switch
            {
                TipoTercero.Proveedor => query.Where(t => t.Tipo == TipoTercero.Proveedor || t.Tipo == TipoTercero.Ambos),
                TipoTercero.Cliente => query.Where(t => t.Tipo == TipoTercero.Cliente || t.Tipo == TipoTercero.Ambos),
                _ => query.Where(t => t.Tipo == tipo.Value)
            };
        }

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var term = $"%{busqueda.Trim()}%";
            query = query.Where(t => EF.Functions.ILike(t.Documento, term) || EF.Functions.ILike(t.Nombre, term));
        }

        return await query
            .OrderBy(t => t.Nombre)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(Tercero tercero, CancellationToken cancellationToken = default)
    {
        return _context.Terceros.AddAsync(tercero, cancellationToken).AsTask();
    }
}

