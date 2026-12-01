namespace StockFlow.Application.DTOs;

public class CompraDto
{
    public Guid Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public Guid ProveedorId { get; set; }
    public string ProveedorNombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public string? MotivoAnulacion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaConfirmacion { get; set; }
    public List<CompraDetalleDto> Detalles { get; set; } = new();
}

