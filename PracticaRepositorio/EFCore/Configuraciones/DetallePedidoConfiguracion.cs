using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class DetallePedidoConfiguracion : IEntityTypeConfiguration<DetallePedido>
    {//configuracion representa la configuracion de la entidad DetallePedido en EF Core osea mapea la clase DetallePedido a la tabla detallepedido en la base de datos
        public void Configure(EntityTypeBuilder<DetallePedido> builder)
        {
            builder.ToTable("detallepedido"); //nombre de la tabla en la base de datos

            builder.HasKey(p => p.Id); // Id viene de EntidadComun y mapea a idclientes que es el nombre en la base de datos

            builder.Property(p => p.Id)
                   .HasColumnName("iddetallepedido");

            builder.Property(p => p.IdPedido)
                   .HasColumnName("pedidoid")
                   .IsRequired();
            builder.Property(p => p.IdProducto)
                   .HasColumnName("productoid")
                   .IsRequired();

            builder.Property(p => p.Cantidad)
                   .HasColumnName("cantidad")
                   .IsRequired();
            builder.Property(p => p.Precio)
                   .HasColumnName("precio")
                   .IsRequired();
            builder.HasOne(d => d.Producto)
                    .WithMany()
                    .HasForeignKey(d => d.IdProducto);
            builder.HasOne<Pedido>()               // cada detalle pertenece a un pedido
                    .WithMany(p => p.Detalles)      // un pedido tiene muchos detalles
                    .HasForeignKey(d => d.IdPedido) // FK en DetallePedido
                    ;
            builder.HasOne(d => d.UnidadVenta)
                   .WithMany()
                   .HasForeignKey(d => d.IdUnidadVenta)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.Property(d => d.IdUnidadVenta).HasColumnName("IdUnidadVenta");

            // Configuración de las propiedades heredadas de EntidadComun
            builder.Property(c => c.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(c => c.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(c => c.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(c => c.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(c => c.Borrado).HasColumnName("Borrado");
        }
    }
}