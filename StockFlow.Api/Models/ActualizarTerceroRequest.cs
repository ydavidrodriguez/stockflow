using StockFlow.Domain.Enums;

namespace StockFlow.Api.Models;

public class ActualizarTerceroRequest
{
    public string Documento { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public TipoTercero Tipo { get; set; }
}

