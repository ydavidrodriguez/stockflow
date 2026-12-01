using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Ventas.Commands;
using StockFlow.Application.Features.Ventas.Queries;
using StockFlow.Domain.Enums;

namespace StockFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentasController : ControllerBase
{
    private readonly IMediator _mediator;

    public VentasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VentaDto>>> Listar(
        [FromQuery] EstadoDocumento? estado,
        [FromQuery] Guid? clienteId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ListarVentasQuery(estado, clienteId), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VentaDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ObtenerVentaPorIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<VentaDto>> Crear(
        [FromBody] CrearVentaCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VentaDto>> Actualizar(
        Guid id,
        [FromBody] ActualizarVentaRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActualizarVentaCommand(id, request.ClienteId, request.Lineas);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new EliminarVentaCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/confirmar")]
    public async Task<ActionResult<VentaDto>> Confirmar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ConfirmarVentaCommand(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:guid}/anular")]
    public async Task<ActionResult<VentaDto>> Anular(
        Guid id,
        [FromBody] AnularDocumentoRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new AnularVentaCommand(id, request.Motivo), cancellationToken);
        return Ok(result);
    }
}

