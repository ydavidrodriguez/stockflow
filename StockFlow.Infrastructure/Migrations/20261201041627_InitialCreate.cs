using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "seq_compra_numero");

            migrationBuilder.CreateSequence(
                name: "seq_venta_numero");

            migrationBuilder.CreateTable(
                name: "producto",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    sku = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    precio_venta = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    costo_promedio = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    stock_actual = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    stock_minimo = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_producto", x => x.id);
                    table.CheckConstraint("ck_producto_costo_promedio", "costo_promedio >= 0");
                    table.CheckConstraint("ck_producto_precio_venta", "precio_venta >= 0");
                    table.CheckConstraint("ck_producto_stock_actual", "stock_actual >= 0");
                    table.CheckConstraint("ck_producto_stock_minimo", "stock_minimo >= 0");
                });

            migrationBuilder.CreateTable(
                name: "tercero",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tercero", x => x.id);
                    table.CheckConstraint("ck_tercero_tipo", "tipo IN ('Proveedor','Cliente','Ambos')");
                });

            migrationBuilder.CreateTable(
                name: "movimiento_inventario",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_movimiento = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    documento_tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    documento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    documento_numero = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    cantidad = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    costo_unitario = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    saldo_anterior = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    saldo_resultante = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimiento_inventario", x => x.id);
                    table.CheckConstraint("ck_movimiento_cantidad", "cantidad > 0");
                    table.CheckConstraint("ck_movimiento_costo_unitario", "costo_unitario >= 0");
                    table.CheckConstraint("ck_movimiento_documento_tipo", "documento_tipo IN ('Compra','Venta')");
                    table.CheckConstraint("ck_movimiento_saldo_anterior", "saldo_anterior >= 0");
                    table.CheckConstraint("ck_movimiento_saldo_resultante", "saldo_resultante >= 0");
                    table.CheckConstraint("ck_movimiento_tipo", "tipo_movimiento IN ('EntradaCompra','SalidaVenta','SalidaAnulacionCompra','EntradaAnulacionVenta')");
                    table.ForeignKey(
                        name: "FK_movimiento_inventario_producto_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "compra",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    proveedor_id = table.Column<Guid>(type: "uuid", nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    motivo_anulacion = table.Column<string>(type: "text", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_confirmacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compra", x => x.id);
                    table.CheckConstraint("ck_compra_estado", "estado IN ('Borrador','Confirmada','Anulada')");
                    table.CheckConstraint("ck_compra_fecha_confirmacion", "estado = 'Borrador' OR fecha_confirmacion IS NOT NULL");
                    table.CheckConstraint("ck_compra_motivo_anulacion", "estado <> 'Anulada' OR (motivo_anulacion IS NOT NULL AND btrim(motivo_anulacion) <> '')");
                    table.ForeignKey(
                        name: "FK_compra_tercero_proveedor_id",
                        column: x => x.proveedor_id,
                        principalTable: "tercero",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "venta",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    cliente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    costo_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    motivo_anulacion = table.Column<string>(type: "text", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_confirmacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_venta", x => x.id);
                    table.CheckConstraint("ck_venta_estado", "estado IN ('Borrador','Confirmada','Anulada')");
                    table.CheckConstraint("ck_venta_fecha_confirmacion", "estado = 'Borrador' OR fecha_confirmacion IS NOT NULL");
                    table.CheckConstraint("ck_venta_motivo_anulacion", "estado <> 'Anulada' OR (motivo_anulacion IS NOT NULL AND btrim(motivo_anulacion) <> '')");
                    table.ForeignKey(
                        name: "FK_venta_tercero_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "tercero",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "compra_detalle",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    compra_id = table.Column<Guid>(type: "uuid", nullable: false),
                    producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cantidad = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    costo_unitario = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compra_detalle", x => x.id);
                    table.CheckConstraint("ck_compra_detalle_cantidad", "cantidad > 0");
                    table.CheckConstraint("ck_compra_detalle_costo_unitario", "costo_unitario >= 0");
                    table.ForeignKey(
                        name: "FK_compra_detalle_compra_compra_id",
                        column: x => x.compra_id,
                        principalTable: "compra",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_compra_detalle_producto_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "venta_detalle",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    venta_id = table.Column<Guid>(type: "uuid", nullable: false),
                    producto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cantidad = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    costo_unitario_snapshot = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_venta_detalle", x => x.id);
                    table.CheckConstraint("ck_venta_detalle_cantidad", "cantidad > 0");
                    table.CheckConstraint("ck_venta_detalle_costo_snapshot", "costo_unitario_snapshot >= 0");
                    table.CheckConstraint("ck_venta_detalle_precio_unitario", "precio_unitario >= 0");
                    table.ForeignKey(
                        name: "FK_venta_detalle_producto_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_venta_detalle_venta_venta_id",
                        column: x => x.venta_id,
                        principalTable: "venta",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_compra_proveedor_id",
                table: "compra",
                column: "proveedor_id");

            migrationBuilder.CreateIndex(
                name: "ux_compra_numero",
                table: "compra",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_compra_detalle_producto_id",
                table: "compra_detalle",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ux_compra_detalle_compra_producto",
                table: "compra_detalle",
                columns: new[] { "compra_id", "producto_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_movimiento_inventario_producto_fecha",
                table: "movimiento_inventario",
                columns: new[] { "producto_id", "fecha" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ux_producto_sku",
                table: "producto",
                column: "sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_tercero_documento",
                table: "tercero",
                column: "documento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_venta_cliente_id",
                table: "venta",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ux_venta_numero",
                table: "venta",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_venta_detalle_producto_id",
                table: "venta_detalle",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ux_venta_detalle_venta_producto",
                table: "venta_detalle",
                columns: new[] { "venta_id", "producto_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "compra_detalle");

            migrationBuilder.DropTable(
                name: "movimiento_inventario");

            migrationBuilder.DropTable(
                name: "venta_detalle");

            migrationBuilder.DropTable(
                name: "compra");

            migrationBuilder.DropTable(
                name: "producto");

            migrationBuilder.DropTable(
                name: "venta");

            migrationBuilder.DropTable(
                name: "tercero");

            migrationBuilder.DropSequence(
                name: "seq_compra_numero");

            migrationBuilder.DropSequence(
                name: "seq_venta_numero");
        }
    }
}
