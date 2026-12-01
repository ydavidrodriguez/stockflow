namespace StockFlow.Api.Models;

public class ActualizarProductoRequest
{
    public string Sku { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal PrecioVenta { get; set; }
    public decimal StockMinimo { get; set; }
}

