namespace StockFlow.Application.DTOs;

public class LineaCompraDto
{
    public Guid ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
}

