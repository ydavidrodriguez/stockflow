using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Data.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("venta", t =>
        {
            t.HasCheckConstraint("ck_venta_estado", "estado IN ('Borrador','Confirmada','Anulada')");
            t.HasCheckConstraint("ck_venta_fecha_confirmacion", "estado = 'Borrador' OR fecha_confirmacion IS NOT NULL");
            t.HasCheckConstraint("ck_venta_motivo_anulacion", "estado <> 'Anulada' OR (motivo_anulacion IS NOT NULL AND btrim(motivo_anulacion) <> '')");
        });

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(v => v.Numero).HasColumnName("numero").HasMaxLength(30).IsRequired();
        builder.Property(v => v.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(v => v.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(v => v.Total).HasColumnName("total").HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.CostoTotal).HasColumnName("costo_total").HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.MotivoAnulacion).HasColumnName("motivo_anulacion");
        builder.Property(v => v.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
        builder.Property(v => v.FechaConfirmacion).HasColumnName("fecha_confirmacion");

        builder.HasIndex(v => v.Numero).IsUnique().HasDatabaseName("ux_venta_numero");

        builder.HasOne(v => v.Cliente)
            .WithMany()
            .HasForeignKey(v => v.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.Detalles)
            .WithOne()
            .HasForeignKey(d => d.VentaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
