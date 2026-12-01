using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Data.Configurations;

public class CompraDetalleConfiguration : IEntityTypeConfiguration<CompraDetalle>
{
    public void Configure(EntityTypeBuilder<CompraDetalle> builder)
    {
        builder.ToTable("compra_detalle", t =>
        {
            t.HasCheckConstraint("ck_compra_detalle_cantidad", "cantidad > 0");
            t.HasCheckConstraint("ck_compra_detalle_costo_unitario", "costo_unitario >= 0");
        });

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(d => d.CompraId).HasColumnName("compra_id").IsRequired();
        builder.Property(d => d.ProductoId).HasColumnName("producto_id").IsRequired();
        builder.Property(d => d.Cantidad).HasColumnName("cantidad").HasPrecision(18, 3).IsRequired();
        builder.Property(d => d.CostoUnitario).HasColumnName("costo_unitario").HasPrecision(18, 4).IsRequired();
        builder.Property(d => d.Subtotal).HasColumnName("subtotal").HasPrecision(18, 2).IsRequired();

        builder.HasIndex(d => new { d.CompraId, d.ProductoId })
            .IsUnique()
            .HasDatabaseName("ux_compra_detalle_compra_producto");

        builder.HasOne(d => d.Producto)
            .WithMany()
            .HasForeignKey(d => d.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

