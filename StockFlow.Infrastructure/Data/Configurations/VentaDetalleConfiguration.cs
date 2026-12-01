using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Data.Configurations;

public class VentaDetalleConfiguration : IEntityTypeConfiguration<VentaDetalle>
{
    public void Configure(EntityTypeBuilder<VentaDetalle> builder)
    {
        builder.ToTable("venta_detalle", t =>
        {
            t.HasCheckConstraint("ck_venta_detalle_cantidad", "cantidad > 0");
            t.HasCheckConstraint("ck_venta_detalle_precio_unitario", "precio_unitario >= 0");
            t.HasCheckConstraint("ck_venta_detalle_costo_snapshot", "costo_unitario_snapshot >= 0");
        });

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(d => d.VentaId).HasColumnName("venta_id").IsRequired();
        builder.Property(d => d.ProductoId).HasColumnName("producto_id").IsRequired();
        builder.Property(d => d.Cantidad).HasColumnName("cantidad").HasPrecision(18, 3).IsRequired();
        builder.Property(d => d.PrecioUnitario).HasColumnName("precio_unitario").HasPrecision(18, 2).IsRequired();
        builder.Property(d => d.CostoUnitarioSnapshot).HasColumnName("costo_unitario_snapshot").HasPrecision(18, 4).IsRequired();
        builder.Property(d => d.Subtotal).HasColumnName("subtotal").HasPrecision(18, 2).IsRequired();

        builder.HasIndex(d => new { d.VentaId, d.ProductoId })
            .IsUnique()
            .HasDatabaseName("ux_venta_detalle_venta_producto");

        builder.HasOne(d => d.Producto)
            .WithMany()
            .HasForeignKey(d => d.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

