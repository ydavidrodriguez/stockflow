using StockFlow.Domain.Enums;

namespace StockFlow.Domain.Entities;

public class Compra
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Numero { get; set; } = string.Empty;
    public Guid ProveedorId { get; set; }
    public Tercero? Proveedor { get; set; }
    public EstadoDocumento Estado { get; set; } = EstadoDocumento.Borrador;
    public decimal Total { get; set; }
    public string? MotivoAnulacion { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaConfirmacion { get; set; }
    public List<CompraDetalle> Detalles { get; set; } = new();
}
