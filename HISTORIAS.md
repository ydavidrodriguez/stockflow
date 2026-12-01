# Historias de usuario y criterios de aceptación

Las reglas `RN-xx` están definidas en [`DECISIONES.md`](DECISIONES.md).

## Épica 1: Maestros

### HU-01 Gestionar productos
- **CA-01.1** `SKU` obligatorio y único (sin distinguir mayúsculas ni espacios extremos).
- **CA-01.2** `PrecioVenta >= 0` y `StockMinimo >= 0`.
- **CA-01.3** Un producto nuevo inicia con `StockActual = 0` y `CostoPromedio = 0`. El stock no se edita a mano; solo cambia por movimientos.
- **CA-01.4** No se eliminan productos con historial: se desactivan. Un producto inactivo no entra a documentos nuevos.

### HU-02 Gestionar terceros
- **CA-02.1** `Documento` único, `Nombre` y `Tipo` (`Proveedor`, `Cliente`, `Ambos`).
- **CA-02.2** Las compras solo admiten `Proveedor` o `Ambos`; las ventas, `Cliente` o `Ambos`.

## Épica 2: Compras

### HU-03 Crear y editar compra en borrador
- **CA-03.1** Proveedor válido y al menos una línea.
- **CA-03.2** `Cantidad > 0` y `CostoUnitario >= 0`. Un producto repetido en la misma compra se rechaza con `422`.
- **CA-03.3** En `Borrador` puede editarse o eliminarse sin afectar stock ni Kardex.
- **CA-03.4** El `Total` lo calcula siempre el backend.

### HU-04 Confirmar compra
- **CA-04.1** Solo desde `Borrador`.
- **CA-04.2** En una transacción, por línea: recalcular CPP (RN-03), incrementar stock e insertar `EntradaCompra` en el Kardex.
- **CA-04.3** Pasa a `Confirmada` y queda inmutable.
- **CA-04.4** Dos confirmaciones simultáneas de la misma compra: solo una se aplica (RN-07).

### HU-05 Anular compra
- **CA-05.1** Solo desde `Confirmada`, con `MotivoAnulacion`.
- **CA-05.2** Si algún producto quedaría con stock negativo, se bloquea con `409`.
- **CA-05.3** Si es válida: descuenta stock al CPP vigente sin alterarlo, registra `SalidaAnulacionCompra` y pasa a `Anulada`.

## Épica 3: Ventas

### HU-06 Crear y editar venta en borrador
- **CA-06.1** Cliente válido, al menos una línea con `Cantidad > 0` y `PrecioUnitario >= 0`.
- **CA-06.2** El formulario sugiere el `PrecioVenta` y muestra el stock disponible.
- **CA-06.3** El borrador no reserva ni descuenta inventario.

### HU-07 Confirmar venta
- **CA-07.1** Solo desde `Borrador`, con productos activos.
- **CA-07.2** En una transacción: bloquear el documento y luego los productos (`FOR UPDATE`, orden por `Id`); validar `Stock >= Cantidad` en todas las líneas (si falla alguna, `409` y rollback total); guardar `CostoUnitarioSnapshot`; descontar stock; insertar `SalidaVenta`.
- **CA-07.3** Dos solicitudes concurrentes sobre las últimas unidades nunca producen stock negativo.

### HU-08 Anular venta
- **CA-08.1** Solo desde `Confirmada`, con `MotivoAnulacion`.
- **CA-08.2** Reingresa al snapshot original, recalcula el CPP (RN-05) y registra `EntradaAnulacionVenta`.

## Épica 4: Trazabilidad

### HU-09 Consultar Kardex
- **CA-09.1** Filtros por producto, tipo de movimiento y rango de fechas.
- **CA-09.2** Cada fila: fecha, producto, tipo, documento origen, cantidad con signo, costo unitario y `SaldoResultante`.

### HU-10 Dashboard
- **CA-10.1** Valorización total (`Σ StockActual × CostoPromedio`).
- **CA-10.2** Productos con alerta (`StockActual <= StockMinimo`).
- **CA-10.3** Total de compras y de ventas confirmadas, y margen bruto. Las anuladas no cuentan (RN-12).
