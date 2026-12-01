namespace StockFlow.Application.DTOs;

public class AlertaStockBajoDto
{
    public Guid ProductoId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }
}

