using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class PedidoConfiguracion : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.ToTable("pedido"); //nombre de la tabla en la base de datos

            builder.HasKey(p => p.Id); // Id viene de EntidadComun y mapea a idclientes que es el nombre en la base de datos

            builder.Property(p => p.Id)
                   .HasColumnName("Idpedido");

            builder.Property(p => p.FechaPedido)
                   .HasColumnName("Fechapedido")
                   .IsRequired();

            //builder.Property(p => p.Cantidad)
            //       .HasColumnName("Cantidad")
            //       .IsRequired();

            // foranea Cliente
            builder.Property(p => p.IdCliente)
                   .HasColumnName("cliente")
                   .IsRequired();
            // Configuración de la relación con Cliente
            builder.HasOne(p => p.Cliente)
                   .WithMany()
                   .HasForeignKey(p => p.IdCliente);
            builder.HasMany(p => p.Detalles)
                   .WithOne(d => d.Pedido)
                   .HasForeignKey(d => d.IdPedido);



            builder.Property(p => p.Estado)
                   .HasColumnName("Estado") // nombre de columna en la base
                   .HasConversion<int>()    // convierte el enum a int en la base de datos
                   .IsRequired();

            builder.Property(p => p.MetodoPago)
                   .HasColumnName("metodopago")
                   .HasConversion<int?>()  // nullable int en la base
                   .IsRequired(false);     // puede ser null

            builder.Property(p => p.TipoEntrega)
                   .HasColumnName("tipoEntrega")
                   .HasConversion<int>()
                   .IsRequired();

            // Configuración de las propiedades heredadas de EntidadComun
            builder.Property(c => c.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(c => c.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(c => c.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(c => c.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(c => c.Borrado).HasColumnName("Borrado");



        }
    }
}
