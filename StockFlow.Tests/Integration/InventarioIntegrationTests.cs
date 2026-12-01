using System.Net;
using System.Net.Http.Json;
using StockFlow.Application.DTOs;
using StockFlow.Application.Features.Compras.Commands;
using StockFlow.Application.Features.Productos.Commands;
using StockFlow.Application.Features.Terceros.Commands;
using StockFlow.Application.Features.Ventas.Commands;
using StockFlow.Domain.Enums;

namespace StockFlow.Tests.Integration;

public class InventarioIntegrationTests
{
    private static string? GetTestConnectionString() => Environment.GetEnvironmentVariable("TEST_DB");

    private static async Task<(StockFlowWebApplicationFactory Factory, HttpClient Client)> CreateClientAsync()
    {
        var conn = GetTestConnectionString()!;
        var factory = new StockFlowWebApplicationFactory(conn);
        await factory.ResetDatabaseAsync();
        return (factory, factory.CreateClient());
    }

    private static async Task<(ProductoDto Producto, TerceroDto Proveedor, TerceroDto Cliente)> SeedBaseAsync(HttpClient client)
    {
        var prodResp = await client.PostAsJsonAsync("/api/productos",
            new CrearProductoCommand("SKU-100", "Producto Test", 200m, 2m));
        prodResp.EnsureSuccessStatusCode();
        var producto = (await prodResp.Content.ReadFromJsonAsync<ProductoDto>())!;

        var provResp = await client.PostAsJsonAsync("/api/terceros",
            new CrearTerceroCommand("900111222", "Proveedor Uno", TipoTercero.Proveedor));
        provResp.EnsureSuccessStatusCode();
        var proveedor = (await provResp.Content.ReadFromJsonAsync<TerceroDto>())!;

        var cliResp = await client.PostAsJsonAsync("/api/terceros",
            new CrearTerceroCommand("100222333", "Cliente Uno", TipoTercero.Cliente));
        cliResp.EnsureSuccessStatusCode();
        var cliente = (await cliResp.Content.ReadFromJsonAsync<TerceroDto>())!;

        return (producto, proveedor, cliente);
    }

    [Fact]
    public async Task T01_T03_CompraYVenta_ActualizanStockCppSnapshotYKardex()
    {
        if (string.IsNullOrWhiteSpace(GetTestConnectionString())) return;

        var (factory, client) = await CreateClientAsync();
        await using var _ = factory;
        var (producto, proveedor, cliente) = await SeedBaseAsync(client);

        var compraResp = await client.PostAsJsonAsync("/api/compras",
            new CrearCompraCommand(proveedor.Id, [new LineaCompraDto { ProductoId = producto.Id, Cantidad = 10, CostoUnitario = 100 }]));
        compraResp.EnsureSuccessStatusCode();
        var compra = (await compraResp.Content.ReadFromJsonAsync<CompraDto>())!;

        var confirmarCompra = await client.PostAsync($"/api/compras/{compra.Id}/confirmar", null);
        confirmarCompra.EnsureSuccessStatusCode();

        var ventaResp = await client.PostAsJsonAsync("/api/ventas",
            new CrearVentaCommand(cliente.Id, [new LineaVentaDto { ProductoId = producto.Id, Cantidad = 4, PrecioUnitario = 200 }]));
        ventaResp.EnsureSuccessStatusCode();
        var venta = (await ventaResp.Content.ReadFromJsonAsync<VentaDto>())!;

        var confirmarVenta = await client.PostAsync($"/api/ventas/{venta.Id}/confirmar", null);
        confirmarVenta.EnsureSuccessStatusCode();
        var ventaConfirmada = (await confirmarVenta.Content.ReadFromJsonAsync<VentaDto>())!;

        Assert.Equal("Confirmada", ventaConfirmada.Estado);
        Assert.Equal(400m, ventaConfirmada.CostoTotal);
        Assert.Equal(100m, ventaConfirmada.Detalles.Single().CostoUnitarioSnapshot);

        var productoActual = await client.GetFromJsonAsync<ProductoDto>($"/api/productos/{producto.Id}");
        Assert.Equal(6m, productoActual!.StockActual);
        Assert.Equal(100m, productoActual.CostoPromedio);

        var kardex = await client.GetFromJsonAsync<List<MovimientoInventarioDto>>($"/api/kardex?productoId={producto.Id}");
        Assert.Equal(2, kardex!.Count);
        Assert.Equal("SalidaVenta", kardex[0].TipoMovimiento);
        Assert.Equal(6m, kardex[0].SaldoResultante);
    }

    [Fact]
    public async Task T04_VentaConStockInsuficiente_Devuelve409YNoModificaNada()
    {
        if (string.IsNullOrWhiteSpace(GetTestConnectionString())) return;

        var (factory, client) = await CreateClientAsync();
        await using var _ = factory;
        var (producto, _, cliente) = await SeedBaseAsync(client);

        var ventaResp = await client.PostAsJsonAsync("/api/ventas",
            new CrearVentaCommand(cliente.Id, [new LineaVentaDto { ProductoId = producto.Id, Cantidad = 5, PrecioUnitario = 200 }]));
        var venta = (await ventaResp.Content.ReadFromJsonAsync<VentaDto>())!;

        var confirmarResp = await client.PostAsync($"/api/ventas/{venta.Id}/confirmar", null);
        Assert.Equal(HttpStatusCode.Conflict, confirmarResp.StatusCode);

        var ventaDespues = await client.GetFromJsonAsync<VentaDto>($"/api/ventas/{venta.Id}");
        Assert.Equal("Borrador", ventaDespues!.Estado);
    }

    [Fact]
    public async Task T05_DosVentasConcurrentesSobreUltimasUnidades_UnaGanaOtra409()
    {
        if (string.IsNullOrWhiteSpace(GetTestConnectionString())) return;

        var (factory, client) = await CreateClientAsync();
        await using var _ = factory;
        var (producto, proveedor, cliente) = await SeedBaseAsync(client);

        var compraResp = await client.PostAsJsonAsync("/api/compras",
            new CrearCompraCommand(proveedor.Id, [new LineaCompraDto { ProductoId = producto.Id, Cantidad = 5, CostoUnitario = 100 }]));
        var compra = (await compraResp.Content.ReadFromJsonAsync<CompraDto>())!;
        await client.PostAsync($"/api/compras/{compra.Id}/confirmar", null);

        var v1 = (await (await client.PostAsJsonAsync("/api/ventas",
            new CrearVentaCommand(cliente.Id, [new LineaVentaDto { ProductoId = producto.Id, Cantidad = 5, PrecioUnitario = 200 }]))).Content.ReadFromJsonAsync<VentaDto>())!;
        var v2 = (await (await client.PostAsJsonAsync("/api/ventas",
            new CrearVentaCommand(cliente.Id, [new LineaVentaDto { ProductoId = producto.Id, Cantidad = 5, PrecioUnitario = 200 }]))).Content.ReadFromJsonAsync<VentaDto>())!;

        var c1 = factory.CreateClient();
        var c2 = factory.CreateClient();

        var responses = await Task.WhenAll(
            c1.PostAsync($"/api/ventas/{v1.Id}/confirmar", null),
            c2.PostAsync($"/api/ventas/{v2.Id}/confirmar", null));

        var statuses = responses.Select(r => r.StatusCode).OrderBy(s => (int)s).ToArray();
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], statuses);

        var productoActual = await client.GetFromJsonAsync<ProductoDto>($"/api/productos/{producto.Id}");
        Assert.Equal(0m, productoActual!.StockActual);
    }

    [Fact]
    public async Task T07_T08_T12_AnulacionesYDashboard()
    {
        if (string.IsNullOrWhiteSpace(GetTestConnectionString())) return;

        var (factory, client) = await CreateClientAsync();
        await using var _ = factory;
        var (producto, proveedor, cliente) = await SeedBaseAsync(client);

        var compra = (await (await client.PostAsJsonAsync("/api/compras",
            new CrearCompraCommand(proveedor.Id, [new LineaCompraDto { ProductoId = producto.Id, Cantidad = 10, CostoUnitario = 100 }]))).Content.ReadFromJsonAsync<CompraDto>())!;
        await client.PostAsync($"/api/compras/{compra.Id}/confirmar", null);

        var venta = (await (await client.PostAsJsonAsync("/api/ventas",
            new CrearVentaCommand(cliente.Id, [new LineaVentaDto { ProductoId = producto.Id, Cantidad = 4, PrecioUnitario = 200 }]))).Content.ReadFromJsonAsync<VentaDto>())!;
        await client.PostAsync($"/api/ventas/{venta.Id}/confirmar", null);

        // T-07: Anular compra cuando ya se vendió parte del stock -> 409
        var anularCompraResp = await client.PostAsJsonAsync($"/api/compras/{compra.Id}/anular", new { motivo = "Error" });
        Assert.Equal(HttpStatusCode.Conflict, anularCompraResp.StatusCode);

        // T-08: Anular venta reingresa stock
        var anularVentaResp = await client.PostAsJsonAsync($"/api/ventas/{venta.Id}/anular", new { motivo = "Devolución" });
        anularVentaResp.EnsureSuccessStatusCode();

        var productoTrasAnular = await client.GetFromJsonAsync<ProductoDto>($"/api/productos/{producto.Id}");
        Assert.Equal(10m, productoTrasAnular!.StockActual);

        // T-12: Dashboard excluye la venta anulada
        var dashboard = await client.GetFromJsonAsync<DashboardDto>("/api/dashboard");
        Assert.Equal(0, dashboard!.CantidadVentasConfirmadas);
        Assert.Equal(0m, dashboard.TotalVentasConfirmadas);
        Assert.Equal(1, dashboard.CantidadComprasConfirmadas);
    }

    [Fact]
    public async Task T10_DosConfirmacionesSimultaneasDeLaMismaVenta_SoloUnaSeAplica()
    {
        if (string.IsNullOrWhiteSpace(GetTestConnectionString())) return;

        var (factory, client) = await CreateClientAsync();
        await using var _ = factory;
        var (producto, proveedor, cliente) = await SeedBaseAsync(client);

        var compra = (await (await client.PostAsJsonAsync("/api/compras",
            new CrearCompraCommand(proveedor.Id, [new LineaCompraDto { ProductoId = producto.Id, Cantidad = 10, CostoUnitario = 100 }]))).Content.ReadFromJsonAsync<CompraDto>())!;
        await client.PostAsync($"/api/compras/{compra.Id}/confirmar", null);

        var venta = (await (await client.PostAsJsonAsync("/api/ventas",
            new CrearVentaCommand(cliente.Id, [new LineaVentaDto { ProductoId = producto.Id, Cantidad = 3, PrecioUnitario = 200 }]))).Content.ReadFromJsonAsync<VentaDto>())!;

        var c1 = factory.CreateClient();
        var c2 = factory.CreateClient();

        var responses = await Task.WhenAll(
            c1.PostAsync($"/api/ventas/{venta.Id}/confirmar", null),
            c2.PostAsync($"/api/ventas/{venta.Id}/confirmar", null));

        var statuses = responses.Select(r => r.StatusCode).OrderBy(s => (int)s).ToArray();
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], statuses);

        var productoActual = await client.GetFromJsonAsync<ProductoDto>($"/api/productos/{producto.Id}");
        Assert.Equal(7m, productoActual!.StockActual);
    }

    [Fact]
    public async Task EndpointsCrudYFiltros_CubrenRepositoriosYConsultas()
    {
        if (string.IsNullOrWhiteSpace(GetTestConnectionString())) return;

        var (factory, client) = await CreateClientAsync();
        await using var _ = factory;
        var (producto, proveedor, cliente) = await SeedBaseAsync(client);

        // Filtros y actualización de Producto
        var prods = await client.GetFromJsonAsync<List<ProductoDto>>("/api/productos?busqueda=SKU&soloActivos=true");
        Assert.Single(prods!);
        var putProd = await client.PutAsJsonAsync($"/api/productos/{producto.Id}",
            new { sku = "SKU-100", nombre = "Producto Editado", precioVenta = 250m, stockMinimo = 3m });
        putProd.EnsureSuccessStatusCode();
        var patchProd = await client.PatchAsJsonAsync($"/api/productos/{producto.Id}/estado", new { activo = true });
        patchProd.EnsureSuccessStatusCode();

        // Filtros y actualización de Tercero
        var provs = await client.GetFromJsonAsync<List<TerceroDto>>("/api/terceros?busqueda=Proveedor&tipo=Proveedor&soloActivos=true");
        Assert.Single(provs!);
        var clis = await client.GetFromJsonAsync<List<TerceroDto>>("/api/terceros?tipo=Cliente");
        Assert.Single(clis!);
        var putTerc = await client.PutAsJsonAsync($"/api/terceros/{proveedor.Id}",
            new { documento = "900111222", nombre = "Proveedor Editado", tipo = TipoTercero.Ambos });
        putTerc.EnsureSuccessStatusCode();

        // Borrador de compra: listar, editar, eliminar
        var cBorr = (await (await client.PostAsJsonAsync("/api/compras",
            new CrearCompraCommand(proveedor.Id, [new LineaCompraDto { ProductoId = producto.Id, Cantidad = 2, CostoUnitario = 100 }]))).Content.ReadFromJsonAsync<CompraDto>())!;
        var comprasList = await client.GetFromJsonAsync<List<CompraDto>>($"/api/compras?estado=Borrador&proveedorId={proveedor.Id}");
        Assert.Single(comprasList!);
        var putCompra = await client.PutAsJsonAsync($"/api/compras/{cBorr.Id}",
            new { proveedorId = proveedor.Id, lineas = new[] { new LineaCompraDto { ProductoId = producto.Id, Cantidad = 3, CostoUnitario = 100 } } });
        putCompra.EnsureSuccessStatusCode();
        var delCompra = await client.DeleteAsync($"/api/compras/{cBorr.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delCompra.StatusCode);

        // Borrador de venta: listar, editar, eliminar
        var vBorr = (await (await client.PostAsJsonAsync("/api/ventas",
            new CrearVentaCommand(cliente.Id, [new LineaVentaDto { ProductoId = producto.Id, Cantidad = 1, PrecioUnitario = 250 }]))).Content.ReadFromJsonAsync<VentaDto>())!;
        var ventasList = await client.GetFromJsonAsync<List<VentaDto>>($"/api/ventas?estado=Borrador&clienteId={cliente.Id}");
        Assert.Single(ventasList!);
        var putVenta = await client.PutAsJsonAsync($"/api/ventas/{vBorr.Id}",
            new { clienteId = cliente.Id, lineas = new[] { new LineaVentaDto { ProductoId = producto.Id, Cantidad = 2, PrecioUnitario = 250 } } });
        putVenta.EnsureSuccessStatusCode();
        var delVenta = await client.DeleteAsync($"/api/ventas/{vBorr.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delVenta.StatusCode);

        // Kardex y Dashboard con filtros de fechas
        var desde = Uri.EscapeDataString(DateTime.UtcNow.AddDays(-1).ToString("O"));
        var hasta = Uri.EscapeDataString(DateTime.UtcNow.AddDays(1).ToString("O"));
        var kardex = await client.GetFromJsonAsync<List<MovimientoInventarioDto>>(
            $"/api/kardex?productoId={producto.Id}&tipo=EntradaCompra&desde={desde}&hasta={hasta}");
        Assert.Empty(kardex!);

        var dash = await client.GetFromJsonAsync<DashboardDto>($"/api/dashboard?desde={desde}&hasta={hasta}");
        Assert.NotNull(dash);

        // Health endpoint
        var health = await client.GetAsync("/api/health");
        Assert.True(health.IsSuccessStatusCode);
    }
}

