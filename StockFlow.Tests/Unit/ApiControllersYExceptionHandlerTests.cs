using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StockFlow.Api.Controllers;
using StockFlow.Api.Middleware;
using StockFlow.Api.Models;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Compras.Commands;
using StockFlow.Application.Features.Compras.Queries;
using StockFlow.Application.Features.Dashboard.Queries;
using StockFlow.Application.Features.Kardex.Queries;
using StockFlow.Application.Features.Productos.Commands;
using StockFlow.Application.Features.Productos.Queries;
using StockFlow.Application.Features.Terceros.Commands;
using StockFlow.Application.Features.Terceros.Queries;
using StockFlow.Application.Features.Ventas.Commands;
using StockFlow.Application.Features.Ventas.Queries;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Tests.Unit;

public class ApiControllersYExceptionHandlerTests
{
    private readonly Mock<IMediator> _mediator = new();

    [Fact]
    public async Task ProductosController_TodasLasAcciones()
    {
        var id = Guid.NewGuid();
        var dto = new ProductoDto { Id = id, Sku = "S1" };
        _mediator.Setup(m => m.Send(It.IsAny<ListarProductosQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync([dto]);
        _mediator.Setup(m => m.Send(It.IsAny<ObtenerProductoPorIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<CrearProductoCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<ActualizarProductoCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<CambiarEstadoProductoCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);

        var ctrl = new ProductosController(_mediator.Object);
        Assert.IsType<OkObjectResult>((await ctrl.Listar(null, null, CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.ObtenerPorId(id, CancellationToken.None)).Result);
        Assert.IsType<CreatedAtActionResult>((await ctrl.Crear(new CrearProductoCommand("S1", "N", 1, 0), CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.Actualizar(id, new ActualizarProductoRequest { Sku = "S1", Nombre = "N" }, CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.CambiarEstado(id, new CambiarEstadoRequest { Activo = false }, CancellationToken.None)).Result);
    }

    [Fact]
    public async Task TercerosController_TodasLasAcciones()
    {
        var id = Guid.NewGuid();
        var dto = new TerceroDto { Id = id };
        _mediator.Setup(m => m.Send(It.IsAny<ListarTercerosQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync([dto]);
        _mediator.Setup(m => m.Send(It.IsAny<ObtenerTerceroPorIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<CrearTerceroCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<ActualizarTerceroCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<CambiarEstadoTerceroCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);

        var ctrl = new TercerosController(_mediator.Object);
        Assert.IsType<OkObjectResult>((await ctrl.Listar(null, null, null, CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.ObtenerPorId(id, CancellationToken.None)).Result);
        Assert.IsType<CreatedAtActionResult>((await ctrl.Crear(new CrearTerceroCommand("1", "N", TipoTercero.Cliente), CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.Actualizar(id, new ActualizarTerceroRequest { Documento = "1", Nombre = "N", Tipo = TipoTercero.Ambos }, CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.CambiarEstado(id, new CambiarEstadoRequest { Activo = false }, CancellationToken.None)).Result);
    }

    [Fact]
    public async Task ComprasController_TodasLasAcciones()
    {
        var id = Guid.NewGuid();
        var dto = new CompraDto { Id = id };
        _mediator.Setup(m => m.Send(It.IsAny<ListarComprasQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync([dto]);
        _mediator.Setup(m => m.Send(It.IsAny<ObtenerCompraPorIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<CrearCompraCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<ActualizarCompraCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<EliminarCompraCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(MediatR.Unit.Value);
        _mediator.Setup(m => m.Send(It.IsAny<ConfirmarCompraCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);
        _mediator.Setup(m => m.Send(It.IsAny<AnularCompraCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);

        var ctrl = new ComprasController(_mediator.Object);
        Assert.IsType<OkObjectResult>((await ctrl.Listar(null, null, CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.ObtenerPorId(id, CancellationToken.None)).Result);
        Assert.IsType<CreatedAtActionResult>((await ctrl.Crear(new CrearCompraCommand(Guid.NewGuid(), []), CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.Actualizar(id, new ActualizarCompraRequest(), CancellationToken.None)).Result);
        Assert.IsType<NoContentResult>(await ctrl.Eliminar(id, CancellationToken.None));
        Assert.IsType<OkObjectResult>((await ctrl.Confirmar(id, CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await ctrl.Anular(id, new AnularDocumentoRequest { Motivo = "M" }, CancellationToken.None)).Result);
    }

    [Fact]
    public async Task VentasKardexDashboardControllers_TodasLasAcciones()
    {
        var id = Guid.NewGuid();
        var ventaDto = new VentaDto { Id = id };
        _mediator.Setup(m => m.Send(It.IsAny<ListarVentasQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync([ventaDto]);
        _mediator.Setup(m => m.Send(It.IsAny<ObtenerVentaPorIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(ventaDto);
        _mediator.Setup(m => m.Send(It.IsAny<CrearVentaCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(ventaDto);
        _mediator.Setup(m => m.Send(It.IsAny<ActualizarVentaCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(ventaDto);
        _mediator.Setup(m => m.Send(It.IsAny<EliminarVentaCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(MediatR.Unit.Value);
        _mediator.Setup(m => m.Send(It.IsAny<ConfirmarVentaCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(ventaDto);
        _mediator.Setup(m => m.Send(It.IsAny<AnularVentaCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(ventaDto);
        _mediator.Setup(m => m.Send(It.IsAny<ListarKardexQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _mediator.Setup(m => m.Send(It.IsAny<ObtenerDashboardQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(new DashboardDto());

        var vCtrl = new VentasController(_mediator.Object);
        Assert.IsType<OkObjectResult>((await vCtrl.Listar(null, null, CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await vCtrl.ObtenerPorId(id, CancellationToken.None)).Result);
        Assert.IsType<CreatedAtActionResult>((await vCtrl.Crear(new CrearVentaCommand(Guid.NewGuid(), []), CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await vCtrl.Actualizar(id, new ActualizarVentaRequest(), CancellationToken.None)).Result);
        Assert.IsType<NoContentResult>(await vCtrl.Eliminar(id, CancellationToken.None));
        Assert.IsType<OkObjectResult>((await vCtrl.Confirmar(id, CancellationToken.None)).Result);
        Assert.IsType<OkObjectResult>((await vCtrl.Anular(id, new AnularDocumentoRequest { Motivo = "M" }, CancellationToken.None)).Result);

        var kCtrl = new KardexController(_mediator.Object);
        Assert.IsType<OkObjectResult>((await kCtrl.Listar(null, null, null, null, CancellationToken.None)).Result);

        var dCtrl = new DashboardController(_mediator.Object);
        Assert.IsType<OkObjectResult>((await dCtrl.ObtenerResumen(null, null, CancellationToken.None)).Result);
    }

    [Theory]
    [InlineData(typeof(NotFoundException), StatusCodes.Status404NotFound)]
    [InlineData(typeof(ConflictException), StatusCodes.Status409Conflict)]
    [InlineData(typeof(BusinessRuleException), StatusCodes.Status422UnprocessableEntity)]
    [InlineData(typeof(InvalidOperationException), StatusCodes.Status500InternalServerError)]
    public async Task GlobalExceptionHandler_MapeaCodigosHttpCorrectamente(Type exceptionType, int expectedStatus)
    {
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);
        var context = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        var ex = (Exception)Activator.CreateInstance(exceptionType, "detalle")!;

        var handled = await handler.TryHandleAsync(context, ex, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(expectedStatus, context.Response.StatusCode);
    }

    [Fact]
    public async Task GlobalExceptionHandler_ValidationException_Retorna400()
    {
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);
        var context = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        var ex = new ValidationException([new ValidationFailure("Sku", "Obligatorio")]);

        var handled = await handler.TryHandleAsync(context, ex, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
    }
}
