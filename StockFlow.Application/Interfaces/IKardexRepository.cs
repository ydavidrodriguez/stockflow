using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Interfaces;

public interface IKardexRepository
{
    Task AddRangeAsync(IEnumerable<MovimientoInventario> movimientos, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovimientoInventario>> ListAsync(
        Guid? productoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        TipoMovimiento? tipo = null,
        CancellationToken cancellationToken = default);
}

