using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Kardex.Queries;
using StockFlow.Domain.Enums;

namespace StockFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KardexController : ControllerBase
{
    private readonly IMediator _mediator;

    public KardexController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovimientoInventarioDto>>> Listar(
        [FromQuery] Guid? productoId,
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        [FromQuery] TipoMovimiento? tipo,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ListarKardexQuery(productoId, desde, hasta, tipo), cancellationToken);
        return Ok(result);
    }
}

