using StockFlow.Domain.Enums;

namespace StockFlow.Domain.Entities;

public class Tercero
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Documento { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public TipoTercero Tipo { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaActualizacion { get; set; }
}
