namespace StockFlow.Application.DTOs;

public class MovimientoInventarioDto
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public string ProductoSku { get; set; } = string.Empty;
    public string ProductoNombre { get; set; } = string.Empty;
    public string TipoMovimiento { get; set; } = string.Empty;
    public string DocumentoTipo { get; set; } = string.Empty;
    public Guid DocumentoId { get; set; }
    public string DocumentoNumero { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal SaldoAnterior { get; set; }
    public decimal SaldoResultante { get; set; }
    public DateTime Fecha { get; set; }
}

