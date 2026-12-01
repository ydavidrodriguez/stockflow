# StockFlow — Backend (.NET 10 + PostgreSQL)

API de gestión de **Inventario, Compras, Ventas, Kardex y Dashboard** construida con **Clean Architecture** (4 proyectos), **CQRS con MediatR**, **EF Core 10 + PostgreSQL**, bloqueo pesimista `FOR UPDATE` y manejo estándar de errores **RFC 7807 `ProblemDetails`**.

- **Repositorio Frontend (React + TypeScript):** https://github.com/ydavidrodriguez/stokflowweb
- **Decisiones técnicas y reglas de negocio:** [DECISIONES.md](./DECISIONES.md)
- **Historias de usuario y criterios de aceptación:** [HISTORIAS.md](./HISTORIAS.md)

---

## Estructura de la solución

- `StockFlow.Domain`: Entidades puras (1 clase por archivo), enums, excepciones de dominio, `Redondeo` (`AwayFromZero`) y `InventarioDomainService` (CPP, stock, anulaciones).
- `StockFlow.Application`: Casos de uso CQRS (`Features/Productos`, `Terceros`, `Compras`, `Ventas`, `Kardex`, `Dashboard`), DTOs, validadores FluentValidation, AutoMapper e interfaces de repositorios/UnitOfWork.
- `StockFlow.Infrastructure`: `AppDbContext`, configuraciones Fluent API (`numeric(18,x)`, `CHECK`, `UNIQUE`, secuencias `COM-`/`VEN-`), migraciones EF Core, repositorios con `ORDER BY id FOR UPDATE`, `DashboardQueryService` y `JwtTokenService`.
- `StockFlow.Api`: Controladores REST, `GlobalExceptionHandler` (`ProblemDetails` 400/404/409/422/500), Swagger, JWT + `JweEncryptionMiddleware`.
- `StockFlow.Tests`: 54 pruebas unitarias, de integración y de concurrencia contra PostgreSQL real (**97.10% cobertura de líneas**).

---

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- PostgreSQL 16+

---

## Ejecución local

1. **Configurar cadena de conexión** en `StockFlow.Api/appsettings.json` (`ConnectionStrings:DefaultConnection`).

2. **Aplicar migraciones de base de datos:**
   ```bash
   dotnet ef database update --project StockFlow.Infrastructure --startup-project StockFlow.Api
   ```

3. **Ejecutar la API (Swagger disponible en `http://localhost:5000/`):**
   ```bash
   dotnet run --project StockFlow.Api --urls http://localhost:5000
   ```

---

## Pruebas y cobertura

```bash
# Solo pruebas unitarias (sin base de datos)
dotnet test StockFlow.sln

# Pruebas completas (unitarias + integración + concurrencia T-05/T-10) con reporte de cobertura
TEST_DB="Host=localhost;Port=5432;Database=stockflow_test;Username=postgres;Password=postgres" \
  dotnet test StockFlow.Tests/StockFlow.Tests.csproj \
  /p:CollectCoverage=true \
  /p:Exclude="[*]StockFlow.Infrastructure.Migrations.*" \
  /p:ExcludeByFile="**/obj/**/*.cs"
```

---

## Endpoints principales

| Módulo | Endpoints |
| --- | --- |
| Productos | `GET/POST /api/productos`, `GET/PUT /api/productos/{id}`, `PATCH /api/productos/{id}/estado` |
| Terceros | `GET/POST /api/terceros`, `GET/PUT /api/terceros/{id}`, `PATCH /api/terceros/{id}/estado` |
| Compras | `GET/POST /api/compras`, `GET/PUT/DELETE /api/compras/{id}`, `POST /api/compras/{id}/confirmar`, `POST /api/compras/{id}/anular` |
| Ventas | `GET/POST /api/ventas`, `GET/PUT/DELETE /api/ventas/{id}`, `POST /api/ventas/{id}/confirmar`, `POST /api/ventas/{id}/anular` |
| Kardex | `GET /api/kardex?productoId=&tipo=&desde=&hasta=` |
| Dashboard | `GET /api/dashboard?desde=&hasta=` |
| Salud | `GET /api/health` |
