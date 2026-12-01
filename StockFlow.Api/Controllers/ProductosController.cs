using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Productos.Commands;
using StockFlow.Application.Features.Productos.Queries;

namespace StockFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> Listar(
        [FromQuery] string? busqueda,
        [FromQuery] bool? soloActivos,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ListarProductosQuery(busqueda, soloActivos), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductoDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ObtenerProductoPorIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProductoDto>> Crear(
        [FromBody] CrearProductoCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductoDto>> Actualizar(
        Guid id,
        [FromBody] ActualizarProductoRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActualizarProductoCommand(
            id,
            request.Sku,
            request.Nombre,
            request.PrecioVenta,
            request.StockMinimo);

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/estado")]
    public async Task<ActionResult<ProductoDto>> CambiarEstado(
        Guid id,
        [FromBody] CambiarEstadoRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CambiarEstadoProductoCommand(id, request.Activo), cancellationToken);
        return Ok(result);
    }
}

