using StockFlow.Domain.Common;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;
using StockFlow.Domain.Services;

namespace StockFlow.Tests.Unit;

public class InventarioDomainServiceTests
{
    [Fact]
    public void T01_PrimeraCompra_FijaStockYCostoPromedioIgualAlCostoCompra()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Sku = "PROD-01",
            Nombre = "Teclado",
            PrecioVenta = 120_000m,
            CostoPromedio = 0m,
            StockActual = 0m,
            Activo = true
        };
        var compra = new Compra { Id = Guid.NewGuid(), Numero = "COM-0001" };
        var detalle = new CompraDetalle { ProductoId = producto.Id, Cantidad = 10m, CostoUnitario = 80_000m };

        var movimiento = InventarioDomainService.AplicarEntradaCompra(producto, compra, detalle, DateTime.UtcNow);

        Assert.Equal(10m, producto.StockActual);
        Assert.Equal(80_000m, producto.CostoPromedio);
        Assert.Equal(TipoMovimiento.EntradaCompra, movimiento.TipoMovimiento);
        Assert.Equal(0m, movimiento.SaldoAnterior);
        Assert.Equal(10m, movimiento.SaldoResultante);
        Assert.Equal(80_000m, movimiento.CostoUnitario);
    }

    [Fact]
    public void T02_SegundaCompraAOtroCosto_RecalculaCostoPromedioPonderado()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Sku = "PROD-02",
            Nombre = "Mouse",
            StockActual = 10m,
            CostoPromedio = 100m,
            Activo = true
        };
        var compra = new Compra { Id = Guid.NewGuid(), Numero = "COM-0002" };
        var detalle = new CompraDetalle { ProductoId = producto.Id, Cantidad = 30m, CostoUnitario = 140m };

        var movimiento = InventarioDomainService.AplicarEntradaCompra(producto, compra, detalle, DateTime.UtcNow);

        Assert.Equal(40m, producto.StockActual);
        Assert.Equal(130m, producto.CostoPromedio);
        Assert.Equal(10m, movimiento.SaldoAnterior);
        Assert.Equal(40m, movimiento.SaldoResultante);
    }

    [Fact]
    public void AplicarEntradaCompra_CantidadCeroOCostoNegativo_LanzaBusinessRuleException()
    {
        var producto = new Producto { Id = Guid.NewGuid(), Sku = "P1", Nombre = "P1", Activo = true };
        var compra = new Compra { Id = Guid.NewGuid(), Numero = "COM-1" };

        Assert.Throws<BusinessRuleException>(() =>
            InventarioDomainService.AplicarEntradaCompra(producto, compra, new CompraDetalle { Cantidad = 0m, CostoUnitario = 10m }, DateTime.UtcNow));

        Assert.Throws<BusinessRuleException>(() =>
            InventarioDomainService.AplicarEntradaCompra(producto, compra, new CompraDetalle { Cantidad = 2m, CostoUnitario = -1m }, DateTime.UtcNow));
    }

    [Fact]
    public void AplicarSalidaVenta_CantidadCeroOStockInsuficiente_LanzaExcepcion()
    {
        var producto = new Producto { Id = Guid.NewGuid(), Sku = "P1", Nombre = "P1", StockActual = 2m, CostoPromedio = 50m, Activo = true };
        var venta = new Venta { Id = Guid.NewGuid(), Numero = "VEN-1" };

        Assert.Throws<BusinessRuleException>(() =>
            InventarioDomainService.AplicarSalidaVenta(producto, venta, new VentaDetalle { Cantidad = 0m }, DateTime.UtcNow));

        Assert.Throws<ConflictException>(() =>
            InventarioDomainService.AplicarSalidaVenta(producto, venta, new VentaDetalle { Cantidad = 5m }, DateTime.UtcNow));
    }

    [Fact]
    public void AplicarAnulacionCompra_DescuentaStockSinCambiarCpp_YBloqueaSiStockInsuficiente()
    {
        var producto = new Producto { Id = Guid.NewGuid(), Sku = "P1", Nombre = "P1", StockActual = 5m, CostoPromedio = 120m, Activo = true };
        var compra = new Compra { Id = Guid.NewGuid(), Numero = "COM-5" };

        Assert.Throws<ConflictException>(() =>
            InventarioDomainService.AplicarAnulacionCompra(producto, compra, new CompraDetalle { Cantidad = 6m }, DateTime.UtcNow));

        var mov = InventarioDomainService.AplicarAnulacionCompra(producto, compra, new CompraDetalle { Cantidad = 3m }, DateTime.UtcNow);
        Assert.Equal(2m, producto.StockActual);
        Assert.Equal(120m, producto.CostoPromedio);
        Assert.Equal(TipoMovimiento.SalidaAnulacionCompra, mov.TipoMovimiento);
        Assert.Equal(5m, mov.SaldoAnterior);
        Assert.Equal(2m, mov.SaldoResultante);
    }

    [Fact]
    public void T06_EditarOEliminarDocumentoConfirmadoOAnulado_LanzaConflictException()
    {
        InventarioDomainService.ValidarEsBorrador(EstadoDocumento.Borrador, "ok");

        Assert.Throws<ConflictException>(() =>
            InventarioDomainService.ValidarEsBorrador(EstadoDocumento.Confirmada, "No editable"));

        Assert.Throws<ConflictException>(() =>
            InventarioDomainService.ValidarEsBorrador(EstadoDocumento.Anulada, "No editable"));
    }

    [Fact]
    public void ValidarPuedeAnularse_ValidaEstadoYMotivo()
    {
        InventarioDomainService.ValidarPuedeAnularse(EstadoDocumento.Confirmada, "Motivo válido", "ventas");

        Assert.Throws<ConflictException>(() =>
            InventarioDomainService.ValidarPuedeAnularse(EstadoDocumento.Borrador, "Motivo", "ventas"));

        Assert.Throws<BusinessRuleException>(() =>
            InventarioDomainService.ValidarPuedeAnularse(EstadoDocumento.Confirmada, "   ", "ventas"));
    }

    [Fact]
    public void T09_ConfirmarConProductoInactivo_LanzaBusinessRuleException()
    {
        var productoInactivo = new Producto
        {
            Id = Guid.NewGuid(),
            Sku = "INACT-01",
            Nombre = "Monitor descontinuado",
            StockActual = 5m,
            CostoPromedio = 500m,
            Activo = false
        };

        var compra = new Compra { Id = Guid.NewGuid(), Numero = "COM-0003" };
        var detalleCompra = new CompraDetalle { ProductoId = productoInactivo.Id, Cantidad = 2m, CostoUnitario = 500m };

        Assert.Throws<BusinessRuleException>(() =>
            InventarioDomainService.AplicarEntradaCompra(productoInactivo, compra, detalleCompra, DateTime.UtcNow));

        var venta = new Venta { Id = Guid.NewGuid(), Numero = "VEN-0001" };
        var detalleVenta = new VentaDetalle { ProductoId = productoInactivo.Id, Cantidad = 1m, PrecioUnitario = 700m };

        Assert.Throws<BusinessRuleException>(() =>
            InventarioDomainService.AplicarSalidaVenta(productoInactivo, venta, detalleVenta, DateTime.UtcNow));
    }

    [Fact]
    public void T11_RedondeoAwayFromZero_MantieneValorizacionConsistenteTrasOperacionesConDecimales()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Sku = "DEC-01",
            Nombre = "Cable por metro",
            StockActual = 0m,
            CostoPromedio = 0m,
            Activo = true
        };

        var compra1 = new Compra { Id = Guid.NewGuid(), Numero = "COM-0010" };
        var compra2 = new Compra { Id = Guid.NewGuid(), Numero = "COM-0011" };
        var venta1 = new Venta { Id = Guid.NewGuid(), Numero = "VEN-0010" };

        InventarioDomainService.AplicarEntradaCompra(
            producto,
            compra1,
            new CompraDetalle { ProductoId = producto.Id, Cantidad = 3.333m, CostoUnitario = 10.12355m },
            DateTime.UtcNow);

        Assert.Equal(10.1236m, producto.CostoPromedio);

        InventarioDomainService.AplicarEntradaCompra(
            producto,
            compra2,
            new CompraDetalle { ProductoId = producto.Id, Cantidad = 2.667m, CostoUnitario = 15.77775m },
            DateTime.UtcNow);

        Assert.Equal(6.000m, producto.StockActual);
        var cppEsperado = Redondeo.Costo(((3.333m * 10.1236m) + (2.667m * 15.7778m)) / 6.000m);
        Assert.Equal(cppEsperado, producto.CostoPromedio);

        var detalleVenta = new VentaDetalle { ProductoId = producto.Id, Cantidad = 1.5m, PrecioUnitario = 25m };
        InventarioDomainService.AplicarSalidaVenta(producto, venta1, detalleVenta, DateTime.UtcNow);

        Assert.Equal(4.500m, producto.StockActual);
        Assert.Equal(cppEsperado, detalleVenta.CostoUnitarioSnapshot);
        Assert.Equal(cppEsperado, producto.CostoPromedio);
    }

    [Fact]
    public void CalcularNuevoCostoPromedio_CantidadNoPositiva_LanzaBusinessRuleException()
    {
        Assert.Throws<BusinessRuleException>(() =>
            InventarioDomainService.CalcularNuevoCostoPromedio(10m, 100m, 0m, 50m));
    }

    [Fact]
    public void T13_LineaDuplicadaDeProductoEnDocumento_LanzaBusinessRuleException()
    {
        var productoId = Guid.NewGuid();
        var ids = new[] { productoId, Guid.NewGuid(), productoId };

        Assert.Throws<BusinessRuleException>(() =>
            InventarioDomainService.ValidarSinProductosDuplicados(ids));
    }

    [Fact]
    public void AnularVenta_ReingresaAlCostoSnapshotYRecalculaCpp()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Sku = "ANUL-01",
            Nombre = "SSD",
            StockActual = 10m,
            CostoPromedio = 200m,
            Activo = true
        };

        var venta = new Venta { Id = Guid.NewGuid(), Numero = "VEN-0020" };
        var detalle = new VentaDetalle
        {
            ProductoId = producto.Id,
            Cantidad = 10m,
            PrecioUnitario = 300m,
            CostoUnitarioSnapshot = 100m
        };

        var mov = InventarioDomainService.AplicarAnulacionVenta(producto, venta, detalle, DateTime.UtcNow);

        Assert.Equal(20m, producto.StockActual);
        Assert.Equal(150m, producto.CostoPromedio);
        Assert.Equal(TipoMovimiento.EntradaAnulacionVenta, mov.TipoMovimiento);
        Assert.Equal(100m, mov.CostoUnitario);
    }
}
