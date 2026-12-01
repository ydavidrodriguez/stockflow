# DECISIONES — Sistema de Inventario, Compras y Ventas (StockFlow)

Prueba técnica Siesa Business · **.NET 10** · **React + TypeScript** · **PostgreSQL**  
Historias de usuario y criterios de aceptación: ver [HISTORIAS.md](./HISTORIAS.md).

---

## 1. Planteamiento

Un sistema de inventario es un libro mayor de unidades y costos. El riesgo no está en el CRUD sino en la integridad: vender stock inexistente, modificar documentos cerrados, perder el rastro de un saldo o calcular mal un costo.

Por eso el problema se descompone en cuatro módulos alrededor de una fuente de verdad, el **Kardex**:

```mermaid
flowchart LR
    M["Maestros<br/>(Productos y Terceros)"] --> C["Compras<br/>(entradas + CPP)"]
    M --> V["Ventas<br/>(salidas + control de stock)"]
    C --> K["Kardex inmutable"]
    V --> K
    K --> D["Dashboard<br/>(valorización, alertas, margen)"]
```

**Alcance implementado.** Productos, terceros, compras y ventas (`Borrador → Confirmada → Anulada`), Kardex consultable con cantidades con signo, dashboard agregado, pruebas unitarias + integración/concurrencia (>96% cobertura en backend y frontend) y pipelines CI independientes en GitHub Actions.

**Fuera de alcance (deliberado).**

| Excluido | Por qué | Evolución |
| --- | --- | --- |
| Roles, permisos y multitenancy | No suma puntos según el enunciado; el pipeline base de JWT + JWE quedó preparado en infraestructura | `EmpresaId` + roles/claims sobre JWT |
| Varias bodegas | Prioriza profundidad en costos y concurrencia | Tabla `InventarioBodega` |
| Lotes, seriales, vencimientos | Vertical específico, complica FIFO/FEFO | Tabla `Lote` |
| Impuestos y descuentos | No afecta la integridad del inventario | Tasas por línea de detalle |
| Cuentas por pagar/cobrar | Se asume operación de contado | Módulo de tesorería |
| Eventos / mensajería / nube | ACID en un monolito relacional es más simple y verificable | Outbox pattern |

---

## 2. Esquema de datos

```mermaid
erDiagram
    PRODUCTO {
        uuid id PK
        varchar sku UK
        varchar nombre
        numeric precio_venta
        numeric costo_promedio
        numeric stock_actual
        numeric stock_minimo
        boolean activo
    }
    TERCERO {
        uuid id PK
        varchar documento UK
        varchar nombre
        varchar tipo
        boolean activo
    }
    COMPRA {
        uuid id PK
        varchar numero UK
        uuid proveedor_id FK
        varchar estado
        numeric total
        text motivo_anulacion
        timestamptz fecha_confirmacion
    }
    COMPRA_DETALLE {
        uuid id PK
        uuid compra_id FK
        uuid producto_id FK
        numeric cantidad
        numeric costo_unitario
        numeric subtotal
    }
    VENTA {
        uuid id PK
        varchar numero UK
        uuid cliente_id FK
        varchar estado
        numeric total
        numeric costo_total
        text motivo_anulacion
        timestamptz fecha_confirmacion
    }
    VENTA_DETALLE {
        uuid id PK
        uuid venta_id FK
        uuid producto_id FK
        numeric cantidad
        numeric precio_unitario
        numeric costo_unitario_snapshot
        numeric subtotal
    }
    MOVIMIENTO_INVENTARIO {
        uuid id PK
        uuid producto_id FK
        varchar tipo_movimiento
        varchar documento_tipo
        uuid documento_id
        varchar documento_numero
        numeric cantidad
        numeric costo_unitario
        numeric saldo_anterior
        numeric saldo_resultante
        timestamptz fecha
    }

    TERCERO ||--o{ COMPRA : provee
    TERCERO ||--o{ VENTA : compra
    COMPRA ||--|{ COMPRA_DETALLE : contiene
    VENTA ||--|{ VENTA_DETALLE : contiene
    PRODUCTO ||--o{ COMPRA_DETALLE : incluido_en
    PRODUCTO ||--o{ VENTA_DETALLE : incluido_en
    PRODUCTO ||--o{ MOVIMIENTO_INVENTARIO : registra
```

### Tipos y restricciones
- Costos unitarios `numeric(18,4)`, totales `numeric(18,2)`, cantidades y saldos `numeric(18,3)`. Nunca `float`.
- `CHECK`: `stock_actual >= 0`, `precio_venta >= 0`, `costo_promedio >= 0`, `stock_minimo >= 0`, `cantidad > 0` en detalles.
- `CHECK` de estados y tipos: `estado IN ('Borrador','Confirmada','Anulada')`; `tipo IN ('Proveedor','Cliente','Ambos')`; `tipo_movimiento IN ('EntradaCompra','SalidaVenta','SalidaAnulacionCompra','EntradaAnulacionVenta')`.
- `CHECK`: una compra/venta `Confirmada` o `Anulada` tiene `fecha_confirmacion IS NOT NULL`; una `Anulada` tiene `motivo_anulacion` no vacío.
- `UNIQUE (sku)`, `UNIQUE (documento)`, `UNIQUE (compra_id, producto_id)`, `UNIQUE (venta_id, producto_id)`.
- Índice `(producto_id, fecha DESC)` en `movimiento_inventario`.
- Numeración con secuencias de PostgreSQL (`seq_compra_numero` → `COM-0001`, `seq_venta_numero` → `VEN-0001`) asignada al crear el borrador; pueden existir huecos si una transacción hace rollback.

### Ciclo de vida

```mermaid
stateDiagram-v2
    [*] --> Borrador
    Borrador --> Borrador : editar líneas
    Borrador --> [*] : eliminar
    Borrador --> Confirmada : confirmar (ACID + Kardex)
    Confirmada --> Anulada : anular (movimiento inverso)
    Anulada --> [*]
```

---

## 3. Reglas de negocio implementadas

| Código | Regla |
| --- | --- |
| RN-01 | Una compra o venta `Confirmada` o `Anulada` no se edita ni se elimina. Toda corrección es por anulación. |
| RN-02 | El stock nunca es negativo: validado en dominio (`InventarioDomainService`) y reforzado con `CHECK` en PostgreSQL. |
| RN-03 | CPP en entradas por compra: `CostoNuevo = (Stock·CostoActual + Cant·CostoCompra) / (Stock + Cant)`. Si `Stock = 0`, `CostoNuevo = CostoCompra`. |
| RN-04 | Salidas al CPP vigente, sin modificarlo. Confirmar una venta copia `Producto.CostoPromedio` a `CostoUnitarioSnapshot`. |
| RN-05 | Anular una venta reingresa al `CostoUnitarioSnapshot` original y recalcula el CPP con la fórmula de RN-03, como una entrada más. |
| RN-06 | Anular una compra descuenta la cantidad al CPP vigente, sin modificar el CPP. Si el stock resultante sería negativo, se bloquea con `409`. No se reescribe el costo de ventas intermedias. |
| RN-07 | Atomicidad: confirmar y anular corren en una transacción (`IUnitOfWork.ExecuteInTransactionAsync`). Se bloquea primero la fila del documento y luego los productos con `FOR UPDATE` ordenados por `Id`. El estado se valida después de adquirir el bloqueo. |
| RN-08 | Kardex append-only: solo `INSERT`. El stock del producto coincide con el `SaldoResultante` de su último movimiento. |
| RN-09 | Productos o terceros inactivos no entran a documentos nuevos ni se confirman; siguen visibles en los históricos. |
| RN-10 | Subtotales, totales y costo total se calculan solo en el backend. No se aceptan líneas con el mismo producto (`422`). |
| RN-11 | Redondeo centralizado en `Redondeo`: costos a 4 decimales, cantidades a 3 y totales a 2, con `MidpointRounding.AwayFromZero`. |
| RN-12 | Dashboard: solo cuenta documentos en estado `Confirmada`. Las anuladas no suman. `MargenBruto = Σ(total venta) − Σ(costo_total)`. |

---

## 4. Decisiones técnicas

| Tema | Decisión | Por qué | Alternativa descartada |
| --- | --- | --- | --- |
| Arquitectura Backend | Clean Architecture en 4 proyectos (`Domain`, `Application`, `Infrastructure`, `Api`) + CQRS con MediatR por módulo (`Features/`) | Escalabilidad, separación clara de responsabilidades y 1 clase por archivo | Vertical Slice en un solo proyecto; `IRepository<T>` genérico |
| Modelo de dominio | Entidades puras (solo propiedades) + `InventarioDomainService` y `Redondeo` en `Domain` | Responsabilidad única (SRP), fácil de instanciar, mapear y probar sin acoplamiento | Entidades con lógica de creación y persistencia mezclada |
| Acceso a datos | EF Core 10 + Npgsql, migraciones, `IUnitOfWork` transaccional y SQL crudo parametrizado para `FOR UPDATE` | Productividad en CRUD/migraciones y control exacto en concurrencia | Dapper puro; repositorio genérico |
| Concurrencia | Bloqueo pesimista ordenado por `Id` (`ORDER BY id FOR UPDATE`) | Consistencia estricta sin reintentos en cliente ni deadlocks | Optimista con `xmin` |
| Seguridad preparada | Pipeline JWT + `JweEncryptionMiddleware` conservado en `Api`/`Infrastructure` | Listo para escalar a autenticación y cifrado de payload sin afectar el consumo actual | Eliminar seguridad del template |
| Errores | RFC 7807 `ProblemDetails` (`GlobalExceptionHandler`: 400/404/409/422/500) | Contrato estándar y mensajes accionables en React | `ApiResponse<T>` genérico o 500 sin detalle |
| Frontend | React 19 + TypeScript + Vite + TanStack Query en repositorio separado (`stokflowweb`) | Estado servidor simple con invalidación automática; ciclo de despliegue independiente | Redux Toolkit; monorepo acoplado |
| Pruebas y CI/CD | xUnit + Moq + Coverlet (97.1% líneas) con Postgres 16 real vía `TEST_DB`; Vitest + Testing Library (96.7% líneas); 2 workflows independientes en GitHub Actions | Verifica reglas reales de BD/concurrencia y evita regresiones en cada push | Depender exclusivamente de mocks o Testcontainers |
| Dashboard | Endpoint único `GET /api/dashboard` con agregados en SQL (`DashboardQueryService`) | Una consulta en BD, sin cálculos financieros en el cliente | Calcular en React desde varias listas |

---

## 5. Supuestos de negocio

- Moneda única (COP), sin tasa de cambio.
- Precios netos, sin impuestos ni descuentos.
- Bodega única.
- Numeración consecutiva asignada al crear el borrador por secuencia de PostgreSQL; huecos por rollback son aceptables.
- Confirmar implica entrega o recepción total e inmediata (sin entregas parciales).
- Operación de contado: no hay cartera ni pagos.

---

## 6. Pruebas automatizadas

Cobertura verificada en CI: **97.10% líneas en backend** (54 pruebas) y **96.73% líneas en frontend** (17 pruebas).

| ID | Caso | Regla | Nivel |
| --- | --- | --- | --- |
| T-01 | Primera compra fija stock y `CostoPromedio = CostoCompra` | RN-03, RN-08 | Unit + Integ |
| T-02 | Segunda compra a otro costo recalcula el CPP | RN-03 | Unit |
| T-03 | Venta descuenta stock, guarda snapshot y registra `SalidaVenta` | RN-04, RN-08 | Integ |
| T-04 | Venta con stock insuficiente: `409` y nada se modifica | RN-02, RN-07 | Integ |
| T-05 | Dos ventas concurrentes sobre las últimas unidades: una gana, otra `409` | RN-02, RN-07 | Integ (concurrencia) |
| T-06 | Editar o eliminar un documento confirmado se rechaza (`409`) | RN-01 | Unit + Integ |
| T-07 | Anular compra con stock ya vendido: `409` | RN-06 | Integ |
| T-08 | Anular venta reingresa stock, crea `EntradaAnulacionVenta` y recalcula CPP | RN-05, RN-08 | Integ |
| T-09 | No se confirma con productos inactivos (`422`) | RN-09 | Unit |
| T-10 | Dos confirmaciones simultáneas de la misma venta: solo una se aplica | RN-07 | Integ (concurrencia) |
| T-11 | Redondeo `AwayFromZero`: valorización consistente tras operaciones con decimales | RN-11 | Unit |
| T-12 | El dashboard excluye documentos anulados | RN-12 | Integ |
| T-13 | Línea duplicada de producto en un documento: `422` | RN-10 | Unit |

---

## 7. Uso de la IA

### Qué delegué
- Generación del código repetitivo de handlers MediatR, validadores FluentValidation, configuraciones Fluent API de EF Core, DTOs y controladores REST.
- Estructura inicial de vistas React + TypeScript y boilerplate de suites de pruebas unitarias (xUnit/Moq y Vitest/Testing Library) y archivos YAML de GitHub Actions.

### Qué revisé y decidí yo
- **Arquitectura del backend:** mantuve Clean Architecture en 4 proyectos (`Domain`, `Application`, `Infrastructure`, `Api`) para priorizar escalabilidad y conservé la infraestructura de JWT + JWE del proyecto base.
- **Separación de responsabilidades en entidades:** decidí mantener las entidades de `Domain/Entities` como modelos puros (1 clase por archivo) y mover las reglas de inventario/CPP a un servicio de dominio (`InventarioDomainService`) y los casos de uso a `Application/Features`.
- **Separación de repositorios y pipelines CI/CD:** decidí separar backend (`stockflow`) y frontend (`stokflowweb`) en dos repositorios independientes con workflows separados en GitHub Actions.
- **Auditoría contra criterios de aceptación (`HISTORIAS.md`):** verifiqué las 10 HU y exigí ajustar el Kardex para mostrar cantidades con signo (`+`/`-`) según `CA-09.2`.

### Dónde se equivocó la IA

| Momento | Qué propuso | Por qué estaba mal | Cómo lo corregí |
| --- | --- | --- | --- |
| Diseño inicial del dominio | Propuso eliminar los 4 proyectos, quitar JWT/JWE y poner métodos de creación y lógica dentro de `Compra.cs` junto con `CompraDetalle` en el mismo archivo | Rompía la arquitectura limpia elegida para escalabilidad, mezclaba responsabilidades en el modelo y agrupaba dos entidades en un solo archivo | Se revirtió a Clean Architecture en 4 proyectos con JWT/JWE intactos, 1 entidad/configuración por archivo y lógica desacoplada en `InventarioDomainService` + handlers |
| Configuración de pipelines | Creó un único `.github/workflows/ci.yml` en monorepo | Backend y frontend se despliegan y versionan en repositorios separados | Se dividió en dos repositorios independientes (`stockflow` y `stokflowweb`), cada uno con su propio workflow |
| Dependencias de pruebas en frontend | Instaló `@testing-library/jest-dom@^8.0.0` junto con `vitest@^4.1.12` | En GitHub Actions `npm ci` falló con `ERESOLVE` porque `jest-dom@8` exige `vitest@>=5 <6` | Se fijó `@testing-library/jest-dom@^6.6.3`, se regeneró `package-lock.json` y se validó `npm ci` + cobertura en CI |
| Vista de Kardex | Mostró la columna `Cantidad` sin signo (`10`, `2`) | `CA-09.2` exige mostrar la cantidad con signo según entrada o salida | Se actualizó `KardexPage.tsx` para renderizar `+`/`-` con color semántico y se añadió la aserción en `KardexPage.test.tsx` |

---

## 8. Código de terceros

Ninguno. Todas las dependencias utilizadas son paquetes estándar de NuGet y npm declarados en los archivos `.csproj` y `package.json`.

