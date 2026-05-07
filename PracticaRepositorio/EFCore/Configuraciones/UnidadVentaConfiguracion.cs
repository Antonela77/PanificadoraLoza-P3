using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class UnidadVentaConfiguracion : IEntityTypeConfiguration<UnidadVenta>
    {
        public void Configure(EntityTypeBuilder<UnidadVenta> builder)
        {
            // mapea a la tabla "productos" que ya existe en MySQL
            builder.ToTable("productos");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                   .HasColumnName("IdProducto");

            builder.Property(u => u.IdTipoProducto)
                   .HasColumnName("Producto")
                   .IsRequired();

            builder.Property(u => u.Unidad)
                   .HasColumnName("Unidad")
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(u => u.Precio)
                   .HasColumnName("Precio")
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();

            builder.Property(u => u.Borrado)
                   .HasColumnName("Borrado")
                   .HasDefaultValue(false);

            // relación: muchas unidades de venta pertenecen a un tipo de producto
            builder.HasOne(u => u.TipoProducto)
                   .WithMany()
                   .HasForeignKey(u => u.IdTipoProducto);

            builder.Property(u => u.CreadoPor)
                   .HasColumnName("CreadoPor");

            builder.Property(u => u.FechaCreado)
                   .HasColumnName("FechaCreado");

            builder.Property(u => u.ActualizadoPor)
                   .HasColumnName("ActualizadoPor");

            builder.Property(u => u.FechaActualizado)
                   .HasColumnName("FechaActualizado");
        }
    }
}