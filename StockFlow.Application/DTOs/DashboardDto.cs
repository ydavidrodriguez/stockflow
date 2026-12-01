namespace StockFlow.Application.DTOs;

public class DashboardDto
{
    public decimal ValorizacionInventario { get; set; }
    public int TotalProductosActivos { get; set; }
    public int ProductosBajoStockMinimo { get; set; }
    public decimal TotalComprasConfirmadas { get; set; }
    public int CantidadComprasConfirmadas { get; set; }
    public decimal TotalVentasConfirmadas { get; set; }
    public decimal CostoTotalVentasConfirmadas { get; set; }
    public decimal MargenBruto { get; set; }
    public int CantidadVentasConfirmadas { get; set; }
    public List<AlertaStockBajoDto> AlertasStockBajo { get; set; } = new();
}

