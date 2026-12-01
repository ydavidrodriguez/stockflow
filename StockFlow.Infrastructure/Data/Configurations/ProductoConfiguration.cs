using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Data.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("producto", t =>
        {
            t.HasCheckConstraint("ck_producto_stock_actual", "stock_actual >= 0");
            t.HasCheckConstraint("ck_producto_precio_venta", "precio_venta >= 0");
            t.HasCheckConstraint("ck_producto_costo_promedio", "costo_promedio >= 0");
            t.HasCheckConstraint("ck_producto_stock_minimo", "stock_minimo >= 0");
        });

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(p => p.Sku).HasColumnName("sku").HasMaxLength(50).IsRequired();
        builder.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(200).IsRequired();
        builder.Property(p => p.PrecioVenta).HasColumnName("precio_venta").HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.CostoPromedio).HasColumnName("costo_promedio").HasPrecision(18, 4).IsRequired();
        builder.Property(p => p.StockActual).HasColumnName("stock_actual").HasPrecision(18, 3).IsRequired();
        builder.Property(p => p.StockMinimo).HasColumnName("stock_minimo").HasPrecision(18, 3).IsRequired();
        builder.Property(p => p.Activo).HasColumnName("activo").IsRequired();
        builder.Property(p => p.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
        builder.Property(p => p.FechaActualizacion).HasColumnName("fecha_actualizacion");

        builder.HasIndex(p => p.Sku).IsUnique().HasDatabaseName("ux_producto_sku");
    }
}

