using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.VentaDTOs;

namespace PracticaCasosDeUso.CasosDeUso.VentaCasosDeUso
{
    // Convierte la entidad Venta en el DTO que viaja al frontend.
    // El total NO se guarda en la base: se calcula sumando cantidad x precio de cada detalle.
    public static class VentaMapeador
    {
        public static VentaRespuestaDTO ADto(Venta v)
        {
            var detalles = v.Detalles.Select(d => new DetalleVentaRespuestaDTO
            {
                IdDetalleVenta = d.Id,
                IdUnidadVenta = d.IdUnidadVenta,
                NombreProducto = d.UnidadVenta?.TipoProducto?.Tipo ?? "",
                Unidad = d.UnidadVenta == null ? "" : NombreUnidad(d.UnidadVenta.Unidad.ToString()),
                Cantidad = d.Cantidad,
                Precio = d.Precio,
                Subtotal = d.Cantidad * d.Precio
            }).ToList();

            return new VentaRespuestaDTO
            {
                IdVenta = v.Id,
                Fecha = v.Fecha,
                FechaRegistro = v.FechaCreado,
                IdVentaCorregida = v.IdVentaCorregida,
                IdCliente = v.IdCliente,
                NombreCliente = v.Cliente == null ? "" : $"{v.Cliente.NombreCliente} {v.Cliente.ApellidoCliente}".Trim(),
                IdUsuario = v.IdUsuario,
                NombreVendedor = v.Usuario?.NombreUsuario ?? "",
                Estado = (int)v.Estado,
                EstadoNombre = v.Estado.ToString(),
                MetodoPago = (int)v.MetodoPago,
                MetodoPagoNombre = NombrePago(v.MetodoPago.ToString()),
                TipoEntrega = (int)v.TipoEntrega,
                TipoEntregaNombre = NombreEntrega(v.TipoEntrega.ToString()),
                MotivoAnulacion = v.MotivoAnulacion,
                Total = detalles.Sum(d => d.Subtotal),
                Detalles = detalles,
                FechaEdicion = v.FechaEdicion,
                NombreUsuarioEdicion = v.UsuarioEdicion?.NombreUsuario
            };
        }

        private static string NombreUnidad(string valor) => valor == "MediaDocena" ? "Media docena" : valor;
        private static string NombrePago(string valor) => valor switch
        {
            "TarjetaDebito" => "Tarjeta de débito",
            "TarjetaCredito" => "Tarjeta de crédito",
            _ => valor
        };

        private static string NombreEntrega(string valor) => valor switch
        {
            "EnElLocal" => "En el local",
            "EnvioADomicilio" => "Envío a domicilio",
            _ => valor
        };
    }
}
