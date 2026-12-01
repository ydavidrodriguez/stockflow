using StockFlow.Application.DTOs;

namespace StockFlow.Api.Models;

public class ActualizarVentaRequest
{
    public Guid ClienteId { get; set; }
    public List<LineaVentaDto> Lineas { get; set; } = new();
}

