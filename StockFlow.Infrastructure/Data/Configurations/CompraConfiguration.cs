using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Data.Configurations;

public class CompraConfiguration : IEntityTypeConfiguration<Compra>
{
    public void Configure(EntityTypeBuilder<Compra> builder)
    {
        builder.ToTable("compra", t =>
        {
            t.HasCheckConstraint("ck_compra_estado", "estado IN ('Borrador','Confirmada','Anulada')");
            t.HasCheckConstraint("ck_compra_fecha_confirmacion", "estado = 'Borrador' OR fecha_confirmacion IS NOT NULL");
            t.HasCheckConstraint("ck_compra_motivo_anulacion", "estado <> 'Anulada' OR (motivo_anulacion IS NOT NULL AND btrim(motivo_anulacion) <> '')");
        });

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(c => c.Numero).HasColumnName("numero").HasMaxLength(30).IsRequired();
        builder.Property(c => c.ProveedorId).HasColumnName("proveedor_id").IsRequired();
        builder.Property(c => c.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(c => c.Total).HasColumnName("total").HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.MotivoAnulacion).HasColumnName("motivo_anulacion");
        builder.Property(c => c.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
        builder.Property(c => c.FechaConfirmacion).HasColumnName("fecha_confirmacion");

        builder.HasIndex(c => c.Numero).IsUnique().HasDatabaseName("ux_compra_numero");

        builder.HasOne(c => c.Proveedor)
            .WithMany()
            .HasForeignKey(c => c.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Detalles)
            .WithOne()
            .HasForeignKey(d => d.CompraId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
