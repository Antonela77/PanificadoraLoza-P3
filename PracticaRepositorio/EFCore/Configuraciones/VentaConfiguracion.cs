using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class VentaConfiguracion : IEntityTypeConfiguration<Venta>
    {
        public void Configure(EntityTypeBuilder<Venta> builder)
        {
            builder.ToTable("ventas");
            builder.HasKey(v => v.Id);
            builder.Property(v => v.Id).HasColumnName("idventas");
            builder.Property(v => v.Fecha).HasColumnName("fecha").IsRequired();
            builder.Property(v => v.IdCliente).HasColumnName("cliente").IsRequired();
            builder.Property(v => v.IdUsuario).HasColumnName("usuario").IsRequired();
            builder.Property(v => v.Estado).HasColumnName("Estado").HasConversion<int>().IsRequired();
            builder.Property(v => v.MotivoAnulacion).HasColumnName("MotivoAnulacion").HasMaxLength(200);

            builder.Property(v => v.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(v => v.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(v => v.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(v => v.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(v => v.Borrado).HasColumnName("Borrado");

            builder.Property(v => v.MetodoPago).HasColumnName("metodoPago").HasConversion<int>().IsRequired();
            builder.Property(v => v.TipoEntrega).HasColumnName("tipoEntrega").HasConversion<int>().IsRequired();

            builder.HasOne(v => v.Cliente)
                   .WithMany()
                   .HasForeignKey(v => v.IdCliente);

            builder.HasOne(v => v.Usuario)
                   .WithMany()
                   .HasForeignKey(v => v.IdUsuario);

            builder.HasMany(v => v.Detalles)
                   .WithOne(d => d.Venta)
                   .HasForeignKey(d => d.IdVenta);

            builder.Property(v => v.IdVentaCorregida).HasColumnName("ventaCorregida");

            builder.HasOne<Venta>()
                   .WithMany()
                   .HasForeignKey(v => v.IdVentaCorregida)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(v => v.IdPedido).HasColumnName("pedido");


            builder.Property(v => v.FechaEdicion).HasColumnName("fechaEdicion");
            builder.Property(v => v.IdUsuarioEdicion).HasColumnName("usuarioEdicion");

            builder.HasOne(v => v.UsuarioEdicion)
                   .WithMany()
                   .HasForeignKey(v => v.IdUsuarioEdicion)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
