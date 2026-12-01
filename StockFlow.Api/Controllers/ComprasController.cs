using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Compras.Commands;
using StockFlow.Application.Features.Compras.Queries;
using StockFlow.Domain.Enums;

namespace StockFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComprasController : ControllerBase
{
    private readonly IMediator _mediator;

    public ComprasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CompraDto>>> Listar(
        [FromQuery] EstadoDocumento? estado,
        [FromQuery] Guid? proveedorId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ListarComprasQuery(estado, proveedorId), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CompraDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ObtenerCompraPorIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CompraDto>> Crear(
        [FromBody] CrearCompraCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CompraDto>> Actualizar(
        Guid id,
        [FromBody] ActualizarCompraRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActualizarCompraCommand(id, request.ProveedorId, request.Lineas);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new EliminarCompraCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/confirmar")]
    public async Task<ActionResult<CompraDto>> Confirmar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ConfirmarCompraCommand(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:guid}/anular")]
    public async Task<ActionResult<CompraDto>> Anular(
        Guid id,
        [FromBody] AnularDocumentoRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new AnularCompraCommand(id, request.Motivo), cancellationToken);
        return Ok(result);
    }
}

