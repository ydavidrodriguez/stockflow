using Moq;
using StockFlow.Application.Features.Terceros.Commands;
using StockFlow.Application.Features.Terceros.Queries;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Tests.Unit;

public class TercerosHandlersTests
{
    private readonly Mock<ITerceroRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    [Fact]
    public async Task ListarYObtenerTerceros()
    {
        var id = Guid.NewGuid();
        var tercero = new Tercero { Id = id, Documento = "9001", Nombre = "ACME", Tipo = TipoTercero.Proveedor };
        _repo.Setup(r => r.ListAsync(null, TipoTercero.Proveedor, true, It.IsAny<CancellationToken>())).ReturnsAsync([tercero]);
        _repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(tercero);

        var mapper = TestMapperFactory.Create();
        var list = await new ListarTercerosHandler(_repo.Object, mapper)
            .Handle(new ListarTercerosQuery(null, TipoTercero.Proveedor, true), CancellationToken.None);
        Assert.Single(list);

        var getHandler = new ObtenerTerceroPorIdHandler(_repo.Object, mapper);
        var dto = await getHandler.Handle(new ObtenerTerceroPorIdQuery(id), CancellationToken.None);
        Assert.Equal("Proveedor", dto.Tipo);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            getHandler.Handle(new ObtenerTerceroPorIdQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task CrearActualizarYCambiarEstadoTercero()
    {
        var id = Guid.NewGuid();
        var tercero = new Tercero { Id = id, Documento = "123", Nombre = "Uno", Tipo = TipoTercero.Cliente, Activo = true };
        _repo.Setup(r => r.ExistsByDocumentoAsync("123", null, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _repo.Setup(r => r.ExistsByDocumentoAsync("DUP", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(tercero);
        _repo.Setup(r => r.ExistsByDocumentoAsync("456", id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _repo.Setup(r => r.ExistsByDocumentoAsync("DUP", id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var mapper = TestMapperFactory.Create();
        var crear = new CrearTerceroHandler(_repo.Object, _uow.Object, mapper);
        var creado = await crear.Handle(new CrearTerceroCommand("123", "Uno", TipoTercero.Cliente), CancellationToken.None);
        Assert.Equal("123", creado.Documento);
        await Assert.ThrowsAsync<ConflictException>(() =>
            crear.Handle(new CrearTerceroCommand("DUP", "X", TipoTercero.Cliente), CancellationToken.None));

        var act = new ActualizarTerceroHandler(_repo.Object, _uow.Object, mapper);
        var updated = await act.Handle(new ActualizarTerceroCommand(id, "456", "Dos", TipoTercero.Ambos), CancellationToken.None);
        Assert.Equal("Ambos", updated.Tipo);
        await Assert.ThrowsAsync<ConflictException>(() =>
            act.Handle(new ActualizarTerceroCommand(id, "DUP", "Dos", TipoTercero.Ambos), CancellationToken.None));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            act.Handle(new ActualizarTerceroCommand(Guid.NewGuid(), "456", "Dos", TipoTercero.Ambos), CancellationToken.None));

        var estado = new CambiarEstadoTerceroHandler(_repo.Object, _uow.Object, mapper);
        var desact = await estado.Handle(new CambiarEstadoTerceroCommand(id, false), CancellationToken.None);
        Assert.False(desact.Activo);
        await Assert.ThrowsAsync<NotFoundException>(() =>
            estado.Handle(new CambiarEstadoTerceroCommand(Guid.NewGuid(), true), CancellationToken.None));
    }

    [Fact]
    public void Validators_Terceros_ValidanReglas()
    {
        Assert.False(new CrearTerceroValidator().Validate(new CrearTerceroCommand("", "", TipoTercero.Cliente)).IsValid);
        Assert.True(new CrearTerceroValidator().Validate(new CrearTerceroCommand("123", "Nombre", TipoTercero.Ambos)).IsValid);

        Assert.False(new ActualizarTerceroValidator().Validate(new ActualizarTerceroCommand(Guid.Empty, "", "", TipoTercero.Cliente)).IsValid);
        Assert.True(new ActualizarTerceroValidator().Validate(new ActualizarTerceroCommand(Guid.NewGuid(), "123", "Nombre", TipoTercero.Proveedor)).IsValid);
    }
}

