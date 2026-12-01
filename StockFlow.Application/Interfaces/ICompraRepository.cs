using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Interfaces;

public interface ICompraRepository
{
    Task<Compra?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Compra?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Compra>> ListAsync(EstadoDocumento? estado = null, Guid? proveedorId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Compra compra, CancellationToken cancellationToken = default);
    void Remove(Compra compra);
}

