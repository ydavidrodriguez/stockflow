using Moq;
using StockFlow.Application.Features.Productos.Commands;
using StockFlow.Application.Features.Productos.Queries;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Tests.Unit;

public class ProductosHandlersTests
{
    private readonly Mock<IProductoRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    [Fact]
    public async Task ListarProductos_RetornaMapeoCorrecto()
    {
        _repo.Setup(r => r.ListAsync("teclado", true, It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Producto { Sku = "TEC-1", Nombre = "Teclado", PrecioVenta = 100m }]);

        var handler = new ListarProductosHandler(_repo.Object, TestMapperFactory.Create());
        var result = await handler.Handle(new ListarProductosQuery("teclado", true), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("TEC-1", result[0].Sku);
    }

    [Fact]
    public async Task ObtenerProductoPorId_CuandoExisteYNoExiste()
    {
        var id = Guid.NewGuid();
        _repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Producto { Id = id, Sku = "P1", Nombre = "Prod 1" });

        var handler = new ObtenerProductoPorIdHandler(_repo.Object, TestMapperFactory.Create());
        var dto = await handler.Handle(new ObtenerProductoPorIdQuery(id), CancellationToken.None);
        Assert.Equal("P1", dto.Sku);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new ObtenerProductoPorIdQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task CrearProducto_ExitoYDuplicado()
    {
        _repo.Setup(r => r.ExistsBySkuAsync("SKU-1", null, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _repo.Setup(r => r.ExistsBySkuAsync("DUP", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new CrearProductoHandler(_repo.Object, _uow.Object, TestMapperFactory.Create());
        var creado = await handler.Handle(new CrearProductoCommand(" sku-1 ", " Mouse ", 50.555m, 2m), CancellationToken.None);

        Assert.Equal("SKU-1", creado.Sku);
        Assert.Equal(50.56m, creado.PrecioVenta);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.Handle(new CrearProductoCommand("dup", "Mouse", 50m, 1m), CancellationToken.None));
    }

    [Fact]
    public async Task ActualizarProducto_ExitoNotFoundYConflict()
    {
        var id = Guid.NewGuid();
        var prod = new Producto { Id = id, Sku = "OLD", Nombre = "Viejo", PrecioVenta = 10m };
        _repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(prod);
        _repo.Setup(r => r.ExistsBySkuAsync("NEW", id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _repo.Setup(r => r.ExistsBySkuAsync("DUP", id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new ActualizarProductoHandler(_repo.Object, _uow.Object, TestMapperFactory.Create());
        var actualizado = await handler.Handle(new ActualizarProductoCommand(id, "new", "Nuevo", 25m, 3m), CancellationToken.None);

        Assert.Equal("NEW", actualizado.Sku);
        Assert.Equal("Nuevo", actualizado.Nombre);

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.Handle(new ActualizarProductoCommand(id, "dup", "Nuevo", 25m, 3m), CancellationToken.None));

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new ActualizarProductoCommand(Guid.NewGuid(), "X", "Y", 1m, 0m), CancellationToken.None));
    }

    [Fact]
    public async Task CambiarEstadoProducto_ExitoYNotFound()
    {
        var id = Guid.NewGuid();
        var prod = new Producto { Id = id, Activo = true };
        _repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(prod);

        var handler = new CambiarEstadoProductoHandler(_repo.Object, _uow.Object, TestMapperFactory.Create());
        var dto = await handler.Handle(new CambiarEstadoProductoCommand(id, false), CancellationToken.None);
        Assert.False(dto.Activo);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new CambiarEstadoProductoCommand(Guid.NewGuid(), true), CancellationToken.None));
    }

    [Fact]
    public void Validators_Productos_ValidanReglas()
    {
        var crearVal = new CrearProductoValidator();
        Assert.False(crearVal.Validate(new CrearProductoCommand("", "", -1, -1)).IsValid);
        Assert.True(crearVal.Validate(new CrearProductoCommand("A", "B", 0, 0)).IsValid);

        var actVal = new ActualizarProductoValidator();
        Assert.False(actVal.Validate(new ActualizarProductoCommand(Guid.Empty, "", "", -1, -1)).IsValid);
        Assert.True(actVal.Validate(new ActualizarProductoCommand(Guid.NewGuid(), "A", "B", 10, 1)).IsValid);
    }
}

