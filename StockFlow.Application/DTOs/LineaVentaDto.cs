namespace StockFlow.Application.DTOs;

public class LineaVentaDto
{
    public Guid ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}

