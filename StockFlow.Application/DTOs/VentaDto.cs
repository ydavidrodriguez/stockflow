namespace StockFlow.Application.DTOs;

public class VentaDto
{
    public Guid Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public Guid ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public decimal CostoTotal { get; set; }
    public string? MotivoAnulacion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaConfirmacion { get; set; }
    public List<VentaDetalleDto> Detalles { get; set; } = new();
}

