using StockFlow.Domain.Common;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Domain.Services;

public static class InventarioDomainService
{
    public static MovimientoInventario AplicarEntradaCompra(
        Producto producto,
        Compra compra,
        CompraDetalle detalle,
        DateTime fechaUtc)
    {
        if (!producto.Activo)
            throw new BusinessRuleException($"El producto '{producto.Sku} - {producto.Nombre}' está inactivo.");

        var cantidad = Redondeo.Cantidad(detalle.Cantidad);
        var costoUnitario = Redondeo.Costo(detalle.CostoUnitario);

        if (cantidad <= 0)
            throw new BusinessRuleException("La cantidad de entrada debe ser mayor a cero.");

        if (costoUnitario < 0)
            throw new BusinessRuleException("El costo unitario no puede ser negativo.");

        var saldoAnterior = producto.StockActual;
        var saldoResultante = Redondeo.Cantidad(saldoAnterior + cantidad);

        producto.CostoPromedio = CalcularNuevoCostoPromedio(saldoAnterior, producto.CostoPromedio, cantidad, costoUnitario);
        producto.StockActual = saldoResultante;
        producto.FechaActualizacion = fechaUtc;

        return new MovimientoInventario
        {
            Id = Guid.NewGuid(),
            ProductoId = producto.Id,
            TipoMovimiento = TipoMovimiento.EntradaCompra,
            DocumentoTipo = TipoDocumentoMovimiento.Compra,
            DocumentoId = compra.Id,
            DocumentoNumero = compra.Numero,
            Cantidad = cantidad,
            CostoUnitario = costoUnitario,
            SaldoAnterior = saldoAnterior,
            SaldoResultante = saldoResultante,
            Fecha = fechaUtc
        };
    }

    public static MovimientoInventario AplicarSalidaVenta(
        Producto producto,
        Venta venta,
        VentaDetalle detalle,
        DateTime fechaUtc)
    {
        if (!producto.Activo)
            throw new BusinessRuleException($"El producto '{producto.Sku} - {producto.Nombre}' está inactivo.");

        var cantidad = Redondeo.Cantidad(detalle.Cantidad);
        if (cantidad <= 0)
            throw new BusinessRuleException("La cantidad de salida debe ser mayor a cero.");

        if (producto.StockActual < cantidad)
            throw new ConflictException(
                $"Stock insuficiente para el producto '{producto.Sku} - {producto.Nombre}'. Disponible: {producto.StockActual}, solicitado: {cantidad}.");

        var saldoAnterior = producto.StockActual;
        var saldoResultante = Redondeo.Cantidad(saldoAnterior - cantidad);
        var costoSnapshot = Redondeo.Costo(producto.CostoPromedio);

        detalle.CostoUnitarioSnapshot = costoSnapshot;
        producto.StockActual = saldoResultante;
        producto.FechaActualizacion = fechaUtc;

        return new MovimientoInventario
        {
            Id = Guid.NewGuid(),
            ProductoId = producto.Id,
            TipoMovimiento = TipoMovimiento.SalidaVenta,
            DocumentoTipo = TipoDocumentoMovimiento.Venta,
            DocumentoId = venta.Id,
            DocumentoNumero = venta.Numero,
            Cantidad = cantidad,
            CostoUnitario = costoSnapshot,
            SaldoAnterior = saldoAnterior,
            SaldoResultante = saldoResultante,
            Fecha = fechaUtc
        };
    }

    public static MovimientoInventario AplicarAnulacionCompra(
        Producto producto,
        Compra compra,
        CompraDetalle detalle,
        DateTime fechaUtc)
    {
        var cantidad = Redondeo.Cantidad(detalle.Cantidad);
        if (producto.StockActual < cantidad)
            throw new ConflictException(
                $"No es posible anular la compra {compra.Numero}: el producto '{producto.Sku} - {producto.Nombre}' tiene stock {producto.StockActual} y se requiere descontar {cantidad}.");

        var saldoAnterior = producto.StockActual;
        var saldoResultante = Redondeo.Cantidad(saldoAnterior - cantidad);
        var costoVigente = Redondeo.Costo(producto.CostoPromedio);

        producto.StockActual = saldoResultante;
        producto.FechaActualizacion = fechaUtc;

        return new MovimientoInventario
        {
            Id = Guid.NewGuid(),
            ProductoId = producto.Id,
            TipoMovimiento = TipoMovimiento.SalidaAnulacionCompra,
            DocumentoTipo = TipoDocumentoMovimiento.Compra,
            DocumentoId = compra.Id,
            DocumentoNumero = compra.Numero,
            Cantidad = cantidad,
            CostoUnitario = costoVigente,
            SaldoAnterior = saldoAnterior,
            SaldoResultante = saldoResultante,
            Fecha = fechaUtc
        };
    }

    public static MovimientoInventario AplicarAnulacionVenta(
        Producto producto,
        Venta venta,
        VentaDetalle detalle,
        DateTime fechaUtc)
    {
        var cantidad = Redondeo.Cantidad(detalle.Cantidad);
        var costoSnapshot = Redondeo.Costo(detalle.CostoUnitarioSnapshot);

        var saldoAnterior = producto.StockActual;
        var saldoResultante = Redondeo.Cantidad(saldoAnterior + cantidad);

        producto.CostoPromedio = CalcularNuevoCostoPromedio(saldoAnterior, producto.CostoPromedio, cantidad, costoSnapshot);
        producto.StockActual = saldoResultante;
        producto.FechaActualizacion = fechaUtc;

        return new MovimientoInventario
        {
            Id = Guid.NewGuid(),
            ProductoId = producto.Id,
            TipoMovimiento = TipoMovimiento.EntradaAnulacionVenta,
            DocumentoTipo = TipoDocumentoMovimiento.Venta,
            DocumentoId = venta.Id,
            DocumentoNumero = venta.Numero,
            Cantidad = cantidad,
            CostoUnitario = costoSnapshot,
            SaldoAnterior = saldoAnterior,
            SaldoResultante = saldoResultante,
            Fecha = fechaUtc
        };
    }

    public static decimal CalcularNuevoCostoPromedio(
        decimal stockActual,
        decimal costoPromedioActual,
        decimal cantidadEntrada,
        decimal costoUnitarioEntrada)
    {
        if (cantidadEntrada <= 0)
            throw new BusinessRuleException("La cantidad de entrada debe ser mayor a cero.");

        if (stockActual == 0m)
            return Redondeo.Costo(costoUnitarioEntrada);

        var nuevoStock = stockActual + cantidadEntrada;
        var costoCalculado = ((stockActual * costoPromedioActual) + (cantidadEntrada * costoUnitarioEntrada)) / nuevoStock;
        return Redondeo.Costo(costoCalculado);
    }

    public static void ValidarSinProductosDuplicados(IEnumerable<Guid> productoIds)
    {
        var vistos = new HashSet<Guid>();
        foreach (var id in productoIds)
        {
            if (!vistos.Add(id))
                throw new BusinessRuleException("No se permiten líneas duplicadas con el mismo producto en un documento.");
        }
    }

    public static void ValidarEsBorrador(EstadoDocumento estado, string mensaje)
    {
        if (estado != EstadoDocumento.Borrador)
            throw new ConflictException(mensaje);
    }

    public static void ValidarPuedeAnularse(EstadoDocumento estado, string motivo, string tipoDocumento)
    {
        if (estado != EstadoDocumento.Confirmada)
            throw new ConflictException($"Solo se pueden anular {tipoDocumento} en estado Confirmada. Estado actual: {estado}.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new BusinessRuleException("El motivo de anulación es obligatorio.");
    }
}

