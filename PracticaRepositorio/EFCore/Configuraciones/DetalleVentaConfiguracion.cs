using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class DetalleVentaConfiguracion : IEntityTypeConfiguration<DetalleVenta>
    {
        public void Configure(EntityTypeBuilder<DetalleVenta> builder)
        {
            builder.ToTable("detalleventa");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.Id).HasColumnName("iddetalleventa");
            builder.Property(d => d.IdVenta).HasColumnName("venta").IsRequired();
            builder.Property(d => d.IdUnidadVenta).HasColumnName("producto").IsRequired();
            builder.Property(d => d.Cantidad).HasColumnName("cantidad").IsRequired();
            builder.Property(d => d.Precio).HasColumnName("precio").HasColumnType("decimal(10,2)").IsRequired();

            builder.Property(d => d.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(d => d.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(d => d.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(d => d.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(d => d.Borrado).HasColumnName("Borrado");

            builder.HasOne(d => d.UnidadVenta)
                   .WithMany()
                   .HasForeignKey(d => d.IdUnidadVenta);
        }
    }
}
