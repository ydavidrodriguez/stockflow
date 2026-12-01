using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Interfaces;

public interface ITerceroRepository
{
    Task<Tercero?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByDocumentoAsync(string documento, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tercero>> ListAsync(string? busqueda = null, TipoTercero? tipo = null, bool? soloActivos = null, CancellationToken cancellationToken = default);
    Task AddAsync(Tercero tercero, CancellationToken cancellationToken = default);
}

