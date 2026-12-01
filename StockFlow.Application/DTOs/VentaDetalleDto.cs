namespace StockFlow.Application.DTOs;

public class VentaDetalleDto
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public string ProductoSku { get; set; } = string.Empty;
    public string ProductoNombre { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal CostoUnitarioSnapshot { get; set; }
    public decimal Subtotal { get; set; }
}

