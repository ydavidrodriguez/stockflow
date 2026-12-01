using Moq;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Ventas.Commands;
using StockFlow.Application.Features.Ventas.Queries;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Tests.Unit;

public class VentasHandlersTests
{
    private readonly Mock<IVentaRepository> _ventaRepo = new();
    private readonly Mock<ITerceroRepository> _terceroRepo = new();
    private readonly Mock<IProductoRepository> _productoRepo = new();
    private readonly Mock<IKardexRepository> _kardexRepo = new();
    private readonly Mock<ISecuenciaDocumentoService> _secuencia = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    public VentasHandlersTests()
    {
        _uow.Setup(u => u.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task<VentaDto>>>(), It.IsAny<CancellationToken>()))
            .Returns((Func<CancellationToken, Task<VentaDto>> fn, CancellationToken ct) => fn(ct));
    }

    [Fact]
    public async Task ListarYObtenerVenta()
    {
        var id = Guid.NewGuid();
        var venta = new Venta { Id = id, Numero = "VEN-0001", Cliente = new Tercero { Nombre = "Cli" } };
        _ventaRepo.Setup(r => r.ListAsync(null, null, It.IsAny<CancellationToken>())).ReturnsAsync([venta]);
        _ventaRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(venta);

        var mapper = TestMapperFactory.Create();
        var list = await new ListarVentasHandler(_ventaRepo.Object, mapper).Handle(new ListarVentasQuery(), CancellationToken.None);
        Assert.Single(list);

        var get = new ObtenerVentaPorIdHandler(_ventaRepo.Object, mapper);
        var dto = await get.Handle(new ObtenerVentaPorIdQuery(id), CancellationToken.None);
        Assert.Equal("VEN-0001", dto.Numero);

        await Assert.ThrowsAsync<NotFoundException>(() => get.Handle(new ObtenerVentaPorIdQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task CrearVenta_ExitoYValidacionesNegocio()
    {
        var cliId = Guid.NewGuid();
        var prodId = Guid.NewGuid();
        var cli = new Tercero { Id = cliId, Nombre = "Cli", Tipo = TipoTercero.Cliente, Activo = true };
        var prod = new Producto { Id = prodId, Sku = "P1", Nombre = "Prod", Activo = true };

        _terceroRepo.Setup(r => r.GetByIdAsync(cliId, It.IsAny<CancellationToken>())).ReturnsAsync(cli);
        _productoRepo.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([prod]);
        _secuencia.Setup(s => s.ObtenerSiguienteNumeroVentaAsync(It.IsAny<CancellationToken>())).ReturnsAsync("VEN-0001");

        var handler = new CrearVentaHandler(_ventaRepo.Object, _terceroRepo.Object, _productoRepo.Object, _secuencia.Object, _uow.Object, TestMapperFactory.Create());

        var dto = await handler.Handle(
            new CrearVentaCommand(cliId, [new LineaVentaDto { ProductoId = prodId, Cantidad = 2, PrecioUnitario = 250 }]),
            CancellationToken.None);

        Assert.Equal("VEN-0001", dto.Numero);
        Assert.Equal(500m, dto.Total);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new CrearVentaCommand(Guid.NewGuid(), [new LineaVentaDto { ProductoId = prodId, Cantidad = 1, PrecioUnitario = 10 }]),
            CancellationToken.None));

        cli.Activo = false;
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new CrearVentaCommand(cliId, [new LineaVentaDto { ProductoId = prodId, Cantidad = 1, PrecioUnitario = 10 }]),
            CancellationToken.None));

        cli.Activo = true;
        cli.Tipo = TipoTercero.Proveedor;
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new CrearVentaCommand(cliId, [new LineaVentaDto { ProductoId = prodId, Cantidad = 1, PrecioUnitario = 10 }]),
            CancellationToken.None));

        cli.Tipo = TipoTercero.Ambos;
        prod.Activo = false;
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new CrearVentaCommand(cliId, [new LineaVentaDto { ProductoId = prodId, Cantidad = 1, PrecioUnitario = 10 }]),
            CancellationToken.None));
    }

    [Fact]
    public async Task ActualizarYEliminarVenta_ExitoYErrores()
    {
        var ventaId = Guid.NewGuid();
        var cliId = Guid.NewGuid();
        var prodId = Guid.NewGuid();
        var cli = new Tercero { Id = cliId, Nombre = "Cli", Tipo = TipoTercero.Cliente, Activo = true };
        var prod = new Producto { Id = prodId, Sku = "P1", Nombre = "Prod", Activo = true };
        var venta = new Venta { Id = ventaId, Numero = "VEN-1", ClienteId = cliId, Estado = EstadoDocumento.Borrador };

        _ventaRepo.Setup(r => r.GetByIdAsync(ventaId, It.IsAny<CancellationToken>())).ReturnsAsync(venta);
        _terceroRepo.Setup(r => r.GetByIdAsync(cliId, It.IsAny<CancellationToken>())).ReturnsAsync(cli);
        _productoRepo.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([prod]);

        var act = new ActualizarVentaHandler(_ventaRepo.Object, _terceroRepo.Object, _productoRepo.Object, _uow.Object, TestMapperFactory.Create());
        var updated = await act.Handle(
            new ActualizarVentaCommand(ventaId, cliId, [new LineaVentaDto { ProductoId = prodId, Cantidad = 2, PrecioUnitario = 300 }]),
            CancellationToken.None);
        Assert.Equal(600m, updated.Total);

        var elim = new EliminarVentaHandler(_ventaRepo.Object, _uow.Object);
        await elim.Handle(new EliminarVentaCommand(ventaId), CancellationToken.None);
        _ventaRepo.Verify(r => r.Remove(venta), Times.Once);

        venta.Estado = EstadoDocumento.Confirmada;
        await Assert.ThrowsAsync<ConflictException>(() => act.Handle(
            new ActualizarVentaCommand(ventaId, cliId, [new LineaVentaDto { ProductoId = prodId, Cantidad = 1, PrecioUnitario = 10 }]),
            CancellationToken.None));
        await Assert.ThrowsAsync<ConflictException>(() => elim.Handle(new EliminarVentaCommand(ventaId), CancellationToken.None));
        await Assert.ThrowsAsync<NotFoundException>(() => elim.Handle(new EliminarVentaCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task ConfirmarYAnularVenta_ExitoYErrores()
    {
        var ventaId = Guid.NewGuid();
        var prodId = Guid.NewGuid();
        var prod = new Producto { Id = prodId, Sku = "P1", Nombre = "Prod", Activo = true, StockActual = 10, CostoPromedio = 80 };
        var venta = new Venta
        {
            Id = ventaId,
            Numero = "VEN-1",
            Estado = EstadoDocumento.Borrador,
            Cliente = new Tercero { Nombre = "Cli", Activo = true },
            Detalles = [new VentaDetalle { ProductoId = prodId, Cantidad = 4, PrecioUnitario = 150, Subtotal = 600 }]
        };

        _ventaRepo.Setup(r => r.GetByIdForUpdateAsync(ventaId, It.IsAny<CancellationToken>())).ReturnsAsync(venta);
        _productoRepo.Setup(r => r.GetByIdsForUpdateAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([prod]);

        var mapper = TestMapperFactory.Create();
        var confirmar = new ConfirmarVentaHandler(_ventaRepo.Object, _productoRepo.Object, _kardexRepo.Object, _uow.Object, mapper);
        var confirmada = await confirmar.Handle(new ConfirmarVentaCommand(ventaId), CancellationToken.None);

        Assert.Equal("Confirmada", confirmada.Estado);
        Assert.Equal(320m, confirmada.CostoTotal);
        Assert.Equal(6m, prod.StockActual);

        var anular = new AnularVentaHandler(_ventaRepo.Object, _productoRepo.Object, _kardexRepo.Object, _uow.Object, mapper);
        var anulada = await anular.Handle(new AnularVentaCommand(ventaId, "Devolución"), CancellationToken.None);
        Assert.Equal("Anulada", anulada.Estado);
        Assert.Equal(10m, prod.StockActual);

        await Assert.ThrowsAsync<NotFoundException>(() => confirmar.Handle(new ConfirmarVentaCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<NotFoundException>(() => anular.Handle(new AnularVentaCommand(Guid.NewGuid(), "X"), CancellationToken.None));
    }

    [Fact]
    public void Validators_Ventas_ValidanReglas()
    {
        var prodId = Guid.NewGuid();
        Assert.False(new CrearVentaValidator().Validate(new CrearVentaCommand(Guid.Empty, [])).IsValid);
        Assert.True(new CrearVentaValidator().Validate(new CrearVentaCommand(Guid.NewGuid(), [new LineaVentaDto { ProductoId = prodId, Cantidad = 1, PrecioUnitario = 10 }])).IsValid);

        Assert.False(new ActualizarVentaValidator().Validate(new ActualizarVentaCommand(Guid.Empty, Guid.Empty, [])).IsValid);
        Assert.True(new ActualizarVentaValidator().Validate(new ActualizarVentaCommand(Guid.NewGuid(), Guid.NewGuid(), [new LineaVentaDto { ProductoId = prodId, Cantidad = 1, PrecioUnitario = 0 }])).IsValid);

        Assert.False(new AnularVentaValidator().Validate(new AnularVentaCommand(Guid.Empty, "")).IsValid);
        Assert.True(new AnularVentaValidator().Validate(new AnularVentaCommand(Guid.NewGuid(), "Motivo")).IsValid);
    }
}

