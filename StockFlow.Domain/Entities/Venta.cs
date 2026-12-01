using StockFlow.Domain.Enums;

namespace StockFlow.Domain.Entities;

public class Venta
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Numero { get; set; } = string.Empty;
    public Guid ClienteId { get; set; }
    public Tercero? Cliente { get; set; }
    public EstadoDocumento Estado { get; set; } = EstadoDocumento.Borrador;
    public decimal Total { get; set; }
    public decimal CostoTotal { get; set; }
    public string? MotivoAnulacion { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaConfirmacion { get; set; }
    public List<VentaDetalle> Detalles { get; set; } = new();
}
