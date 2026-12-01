using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Data.Configurations;

public class TerceroConfiguration : IEntityTypeConfiguration<Tercero>
{
    public void Configure(EntityTypeBuilder<Tercero> builder)
    {
        builder.ToTable("tercero", t =>
        {
            t.HasCheckConstraint("ck_tercero_tipo", "tipo IN ('Proveedor','Cliente','Ambos')");
        });

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(t => t.Documento).HasColumnName("documento").HasMaxLength(50).IsRequired();
        builder.Property(t => t.Nombre).HasColumnName("nombre").HasMaxLength(200).IsRequired();
        builder.Property(t => t.Tipo).HasColumnName("tipo").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(t => t.Activo).HasColumnName("activo").IsRequired();
        builder.Property(t => t.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
        builder.Property(t => t.FechaActualizacion).HasColumnName("fecha_actualizacion");

        builder.HasIndex(t => t.Documento).IsUnique().HasDatabaseName("ux_tercero_documento");
    }
}

