using StockFlow.Application.DTOs;

namespace StockFlow.Api.Models;

public class ActualizarCompraRequest
{
    public Guid ProveedorId { get; set; }
    public List<LineaCompraDto> Lineas { get; set; } = new();
}

