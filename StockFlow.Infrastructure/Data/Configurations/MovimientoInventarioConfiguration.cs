using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Data.Configurations;

public class MovimientoInventarioConfiguration : IEntityTypeConfiguration<MovimientoInventario>
{
    public void Configure(EntityTypeBuilder<MovimientoInventario> builder)
    {
        builder.ToTable("movimiento_inventario", t =>
        {
            t.HasCheckConstraint(
                "ck_movimiento_tipo",
                "tipo_movimiento IN ('EntradaCompra','SalidaVenta','SalidaAnulacionCompra','EntradaAnulacionVenta')");
            t.HasCheckConstraint(
                "ck_movimiento_documento_tipo",
                "documento_tipo IN ('Compra','Venta')");
            t.HasCheckConstraint("ck_movimiento_cantidad", "cantidad > 0");
            t.HasCheckConstraint("ck_movimiento_costo_unitario", "costo_unitario >= 0");
            t.HasCheckConstraint("ck_movimiento_saldo_anterior", "saldo_anterior >= 0");
            t.HasCheckConstraint("ck_movimiento_saldo_resultante", "saldo_resultante >= 0");
        });

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(m => m.ProductoId).HasColumnName("producto_id").IsRequired();
        builder.Property(m => m.TipoMovimiento).HasColumnName("tipo_movimiento").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(m => m.DocumentoTipo).HasColumnName("documento_tipo").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(m => m.DocumentoId).HasColumnName("documento_id").IsRequired();
        builder.Property(m => m.DocumentoNumero).HasColumnName("documento_numero").HasMaxLength(30).IsRequired();
        builder.Property(m => m.Cantidad).HasColumnName("cantidad").HasPrecision(18, 3).IsRequired();
        builder.Property(m => m.CostoUnitario).HasColumnName("costo_unitario").HasPrecision(18, 4).IsRequired();
        builder.Property(m => m.SaldoAnterior).HasColumnName("saldo_anterior").HasPrecision(18, 3).IsRequired();
        builder.Property(m => m.SaldoResultante).HasColumnName("saldo_resultante").HasPrecision(18, 3).IsRequired();
        builder.Property(m => m.Fecha).HasColumnName("fecha").IsRequired();

        builder.HasOne(m => m.Producto)
            .WithMany()
            .HasForeignKey(m => m.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.ProductoId, m.Fecha })
            .IsDescending(false, true)
            .HasDatabaseName("ix_movimiento_inventario_producto_fecha");
    }
}

