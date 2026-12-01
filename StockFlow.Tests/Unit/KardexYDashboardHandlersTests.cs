using FluentValidation;
using Moq;
using StockFlow.Application.Behaviors;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Dashboard.Queries;
using StockFlow.Application.Features.Kardex.Queries;
using StockFlow.Application.Features.Productos.Commands;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;

namespace StockFlow.Tests.Unit;

public class KardexYDashboardHandlersTests
{
    [Fact]
    public async Task ListarKardex_MapeaMovimientos()
    {
        var repo = new Mock<IKardexRepository>();
        repo.Setup(r => r.ListAsync(null, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new MovimientoInventario
                {
                    Producto = new Producto { Sku = "S1", Nombre = "N1" },
                    TipoMovimiento = TipoMovimiento.EntradaCompra,
                    DocumentoTipo = TipoDocumentoMovimiento.Compra,
                    DocumentoNumero = "COM-0001",
                    Cantidad = 5,
                    CostoUnitario = 100,
                    SaldoAnterior = 0,
                    SaldoResultante = 5
                }
            ]);

        var handler = new ListarKardexHandler(repo.Object, TestMapperFactory.Create());
        var result = await handler.Handle(new ListarKardexQuery(), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("EntradaCompra", result[0].TipoMovimiento);
        Assert.Equal("S1", result[0].ProductoSku);
    }

    [Fact]
    public async Task ObtenerDashboard_DelegaAlQueryService()
    {
        var svc = new Mock<IDashboardQueryService>();
        svc.Setup(s => s.ObtenerResumenAsync(null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DashboardDto { ValorizacionInventario = 1500m, MargenBruto = 300m });

        var handler = new ObtenerDashboardHandler(svc.Object);
        var dto = await handler.Handle(new ObtenerDashboardQuery(), CancellationToken.None);

        Assert.Equal(1500m, dto.ValorizacionInventario);
        Assert.Equal(300m, dto.MargenBruto);
    }

    [Fact]
    public async Task ValidationBehavior_LanzaCuandoHayErroresYContinuaCuandoEsValido()
    {
        var validators = new IValidator<CrearProductoCommand>[] { new CrearProductoValidator() };
        var behavior = new ValidationBehavior<CrearProductoCommand, ProductoDto>(validators);

        await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(new CrearProductoCommand("", "", -1, -1), () => Task.FromResult(new ProductoDto()), CancellationToken.None));

        var ok = await behavior.Handle(
            new CrearProductoCommand("SKU", "Prod", 10, 1),
            () => Task.FromResult(new ProductoDto { Sku = "SKU" }),
            CancellationToken.None);

        Assert.Equal("SKU", ok.Sku);
    }
}

