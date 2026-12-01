using Moq;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Compras.Commands;
using StockFlow.Application.Features.Compras.Queries;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Tests.Unit;

public class ComprasHandlersTests
{
    private readonly Mock<ICompraRepository> _compraRepo = new();
    private readonly Mock<ITerceroRepository> _terceroRepo = new();
    private readonly Mock<IProductoRepository> _productoRepo = new();
    private readonly Mock<IKardexRepository> _kardexRepo = new();
    private readonly Mock<ISecuenciaDocumentoService> _secuencia = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    public ComprasHandlersTests()
    {
        _uow.Setup(u => u.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task<CompraDto>>>(), It.IsAny<CancellationToken>()))
            .Returns((Func<CancellationToken, Task<CompraDto>> fn, CancellationToken ct) => fn(ct));
    }

    [Fact]
    public async Task ListarYObtenerCompra()
    {
        var id = Guid.NewGuid();
        var compra = new Compra { Id = id, Numero = "COM-0001", Proveedor = new Tercero { Nombre = "Prov" } };
        _compraRepo.Setup(r => r.ListAsync(null, null, It.IsAny<CancellationToken>())).ReturnsAsync([compra]);
        _compraRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(compra);

        var mapper = TestMapperFactory.Create();
        var list = await new ListarComprasHandler(_compraRepo.Object, mapper).Handle(new ListarComprasQuery(), CancellationToken.None);
        Assert.Single(list);

        var get = new ObtenerCompraPorIdHandler(_compraRepo.Object, mapper);
        var dto = await get.Handle(new ObtenerCompraPorIdQuery(id), CancellationToken.None);
        Assert.Equal("COM-0001", dto.Numero);

        await Assert.ThrowsAsync<NotFoundException>(() => get.Handle(new ObtenerCompraPorIdQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task CrearCompra_ExitoYValidacionesNegocio()
    {
        var provId = Guid.NewGuid();
        var prodId = Guid.NewGuid();
        var prov = new Tercero { Id = provId, Nombre = "Prov", Tipo = TipoTercero.Proveedor, Activo = true };
        var prod = new Producto { Id = prodId, Sku = "P1", Nombre = "Prod", Activo = true };

        _terceroRepo.Setup(r => r.GetByIdAsync(provId, It.IsAny<CancellationToken>())).ReturnsAsync(prov);
        _productoRepo.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([prod]);
        _secuencia.Setup(s => s.ObtenerSiguienteNumeroCompraAsync(It.IsAny<CancellationToken>())).ReturnsAsync("COM-0001");

        var handler = new CrearCompraHandler(_compraRepo.Object, _terceroRepo.Object, _productoRepo.Object, _secuencia.Object, _uow.Object, TestMapperFactory.Create());

        var dto = await handler.Handle(
            new CrearCompraCommand(provId, [new LineaCompraDto { ProductoId = prodId, Cantidad = 2, CostoUnitario = 150 }]),
            CancellationToken.None);

        Assert.Equal("COM-0001", dto.Numero);
        Assert.Equal(300m, dto.Total);

        // Duplicado -> 422
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new CrearCompraCommand(provId, [
                new LineaCompraDto { ProductoId = prodId, Cantidad = 1, CostoUnitario = 10 },
                new LineaCompraDto { ProductoId = prodId, Cantidad = 2, CostoUnitario = 10 }
            ]), CancellationToken.None));

        // Proveedor no existe -> 404
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new CrearCompraCommand(Guid.NewGuid(), [new LineaCompraDto { ProductoId = prodId, Cantidad = 1, CostoUnitario = 10 }]),
            CancellationToken.None));

        // Proveedor inactivo -> 422
        prov.Activo = false;
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new CrearCompraCommand(provId, [new LineaCompraDto { ProductoId = prodId, Cantidad = 1, CostoUnitario = 10 }]),
            CancellationToken.None));

        // Rol incorrecto -> 422
        prov.Activo = true;
        prov.Tipo = TipoTercero.Cliente;
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new CrearCompraCommand(provId, [new LineaCompraDto { ProductoId = prodId, Cantidad = 1, CostoUnitario = 10 }]),
            CancellationToken.None));

        // Producto inactivo -> 422
        prov.Tipo = TipoTercero.Ambos;
        prod.Activo = false;
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new CrearCompraCommand(provId, [new LineaCompraDto { ProductoId = prodId, Cantidad = 1, CostoUnitario = 10 }]),
            CancellationToken.None));
    }

    [Fact]
    public async Task ActualizarYEliminarCompra_ExitoYErrores()
    {
        var compraId = Guid.NewGuid();
        var provId = Guid.NewGuid();
        var prodId = Guid.NewGuid();
        var prov = new Tercero { Id = provId, Nombre = "Prov", Tipo = TipoTercero.Proveedor, Activo = true };
        var prod = new Producto { Id = prodId, Sku = "P1", Nombre = "Prod", Activo = true };
        var compra = new Compra { Id = compraId, Numero = "COM-1", ProveedorId = provId, Estado = EstadoDocumento.Borrador };

        _compraRepo.Setup(r => r.GetByIdAsync(compraId, It.IsAny<CancellationToken>())).ReturnsAsync(compra);
        _terceroRepo.Setup(r => r.GetByIdAsync(provId, It.IsAny<CancellationToken>())).ReturnsAsync(prov);
        _productoRepo.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([prod]);

        var act = new ActualizarCompraHandler(_compraRepo.Object, _terceroRepo.Object, _productoRepo.Object, _uow.Object, TestMapperFactory.Create());
        var updated = await act.Handle(
            new ActualizarCompraCommand(compraId, provId, [new LineaCompraDto { ProductoId = prodId, Cantidad = 3, CostoUnitario = 20 }]),
            CancellationToken.None);
        Assert.Equal(60m, updated.Total);

        var elim = new EliminarCompraHandler(_compraRepo.Object, _uow.Object);
        await elim.Handle(new EliminarCompraCommand(compraId), CancellationToken.None);
        _compraRepo.Verify(r => r.Remove(compra), Times.Once);

        // Confirmada no se edita ni elimina
        compra.Estado = EstadoDocumento.Confirmada;
        await Assert.ThrowsAsync<ConflictException>(() => act.Handle(
            new ActualizarCompraCommand(compraId, provId, [new LineaCompraDto { ProductoId = prodId, Cantidad = 1, CostoUnitario = 10 }]),
            CancellationToken.None));
        await Assert.ThrowsAsync<ConflictException>(() => elim.Handle(new EliminarCompraCommand(compraId), CancellationToken.None));

        // NotFound
        await Assert.ThrowsAsync<NotFoundException>(() => elim.Handle(new EliminarCompraCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task ConfirmarYAnularCompra_ExitoYErrores()
    {
        var compraId = Guid.NewGuid();
        var prodId = Guid.NewGuid();
        var prod = new Producto { Id = prodId, Sku = "P1", Nombre = "Prod", Activo = true, StockActual = 0, CostoPromedio = 0 };
        var compra = new Compra
        {
            Id = compraId,
            Numero = "COM-1",
            Estado = EstadoDocumento.Borrador,
            Proveedor = new Tercero { Nombre = "Prov", Activo = true },
            Detalles = [new CompraDetalle { ProductoId = prodId, Cantidad = 5, CostoUnitario = 100, Subtotal = 500 }]
        };

        _compraRepo.Setup(r => r.GetByIdForUpdateAsync(compraId, It.IsAny<CancellationToken>())).ReturnsAsync(compra);
        _productoRepo.Setup(r => r.GetByIdsForUpdateAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([prod]);

        var mapper = TestMapperFactory.Create();
        var confirmar = new ConfirmarCompraHandler(_compraRepo.Object, _productoRepo.Object, _kardexRepo.Object, _uow.Object, mapper);
        var confirmada = await confirmar.Handle(new ConfirmarCompraCommand(compraId), CancellationToken.None);

        Assert.Equal("Confirmada", confirmada.Estado);
        Assert.Equal(5m, prod.StockActual);
        Assert.Equal(100m, prod.CostoPromedio);

        // Doble confirmación -> Conflict
        await Assert.ThrowsAsync<ConflictException>(() => confirmar.Handle(new ConfirmarCompraCommand(compraId), CancellationToken.None));

        var anular = new AnularCompraHandler(_compraRepo.Object, _productoRepo.Object, _kardexRepo.Object, _uow.Object, mapper);
        var anulada = await anular.Handle(new AnularCompraCommand(compraId, "Error de digitación"), CancellationToken.None);
        Assert.Equal("Anulada", anulada.Estado);
        Assert.Equal(0m, prod.StockActual);

        await Assert.ThrowsAsync<NotFoundException>(() => confirmar.Handle(new ConfirmarCompraCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<NotFoundException>(() => anular.Handle(new AnularCompraCommand(Guid.NewGuid(), "X"), CancellationToken.None));
    }

    [Fact]
    public void Validators_Compras_ValidanReglas()
    {
        var prodId = Guid.NewGuid();
        Assert.False(new CrearCompraValidator().Validate(new CrearCompraCommand(Guid.Empty, [])).IsValid);
        Assert.True(new CrearCompraValidator().Validate(new CrearCompraCommand(Guid.NewGuid(), [new LineaCompraDto { ProductoId = prodId, Cantidad = 1, CostoUnitario = 10 }])).IsValid);

        Assert.False(new ActualizarCompraValidator().Validate(new ActualizarCompraCommand(Guid.Empty, Guid.Empty, [])).IsValid);
        Assert.True(new ActualizarCompraValidator().Validate(new ActualizarCompraCommand(Guid.NewGuid(), Guid.NewGuid(), [new LineaCompraDto { ProductoId = prodId, Cantidad = 1, CostoUnitario = 0 }])).IsValid);

        Assert.False(new AnularCompraValidator().Validate(new AnularCompraCommand(Guid.Empty, "")).IsValid);
        Assert.True(new AnularCompraValidator().Validate(new AnularCompraCommand(Guid.NewGuid(), "Motivo")).IsValid);
    }
}

