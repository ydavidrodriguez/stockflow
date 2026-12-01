using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Services;

public class SecuenciaDocumentoService : ISecuenciaDocumentoService
{
    private readonly AppDbContext _context;

    public SecuenciaDocumentoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> ObtenerSiguienteNumeroCompraAsync(CancellationToken cancellationToken = default)
    {
        var siguiente = await _context.Database
            .SqlQueryRaw<long>("SELECT nextval('seq_compra_numero') AS \"Value\"")
            .SingleAsync(cancellationToken);

        return $"COM-{siguiente:D4}";
    }

    public async Task<string> ObtenerSiguienteNumeroVentaAsync(CancellationToken cancellationToken = default)
    {
        var siguiente = await _context.Database
            .SqlQueryRaw<long>("SELECT nextval('seq_venta_numero') AS \"Value\"")
            .SingleAsync(cancellationToken);

        return $"VEN-{siguiente:D4}";
    }
}

