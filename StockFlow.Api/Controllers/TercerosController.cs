using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Terceros.Commands;
using StockFlow.Application.Features.Terceros.Queries;
using StockFlow.Domain.Enums;

namespace StockFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TercerosController : ControllerBase
{
    private readonly IMediator _mediator;

    public TercerosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TerceroDto>>> Listar(
        [FromQuery] string? busqueda,
        [FromQuery] TipoTercero? tipo,
        [FromQuery] bool? soloActivos,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ListarTercerosQuery(busqueda, tipo, soloActivos), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TerceroDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ObtenerTerceroPorIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<TerceroDto>> Crear(
        [FromBody] CrearTerceroCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TerceroDto>> Actualizar(
        Guid id,
        [FromBody] ActualizarTerceroRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActualizarTerceroCommand(
            id,
            request.Documento,
            request.Nombre,
            request.Tipo);

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/estado")]
    public async Task<ActionResult<TerceroDto>> CambiarEstado(
        Guid id,
        [FromBody] CambiarEstadoRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CambiarEstadoTerceroCommand(id, request.Activo), cancellationToken);
        return Ok(result);
    }
}

