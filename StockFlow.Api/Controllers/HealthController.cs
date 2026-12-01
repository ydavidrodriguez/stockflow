using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Health;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace StockFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IMediator _mediator;

    public HealthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<HealthStatusDto>>> Get()
    {
        var response = await _mediator.Send(new GetHealthQuery());
        return StatusCode(response.StatusCode, response);
    }
}

