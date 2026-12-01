namespace StockFlow.Application.Interfaces;

public interface ISecuenciaDocumentoService
{
    Task<string> ObtenerSiguienteNumeroCompraAsync(CancellationToken cancellationToken = default);
    Task<string> ObtenerSiguienteNumeroVentaAsync(CancellationToken cancellationToken = default);
}

