namespace StockFlow.Domain.Entities;

public class VentaDetalle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VentaId { get; set; }
    public Guid ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal CostoUnitarioSnapshot { get; set; }
    public decimal Subtotal { get; set; }
}

