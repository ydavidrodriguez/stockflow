using StockFlow.Domain.Enums;

namespace StockFlow.Domain.Entities;

public class MovimientoInventario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public TipoMovimiento TipoMovimiento { get; set; }
    public TipoDocumentoMovimiento DocumentoTipo { get; set; }
    public Guid DocumentoId { get; set; }
    public string DocumentoNumero { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal SaldoAnterior { get; set; }
    public decimal SaldoResultante { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}
