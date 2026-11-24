namespace Practica.Blazor.ViewModels.VentaViewModels
{
    public class DetalleVentaRespuestaViewModel
    {
        public int IdDetalleVenta { get; set; }
        public int IdUnidadVenta { get; set; }
        public string NombreProducto { get; set; } = "";
        public string Unidad { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class VentaRespuestaViewModel
    {
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = "";
        public int IdUsuario { get; set; }
        public string NombreVendedor { get; set; } = "";
        public int Estado { get; set; }
        public string EstadoNombre { get; set; } = "";
        public string? MotivoAnulacion { get; set; }
        public decimal Total { get; set; }
        public List<DetalleVentaRespuestaViewModel> Detalles { get; set; } = new();

        // 0 = Activa, 1 = Anulada
        public bool EstaAnulada => Estado == 1;
        public int MetodoPago { get; set; }
        public string MetodoPagoNombre { get; set; } = "";
        public int TipoEntrega { get; set; }
        public string TipoEntregaNombre { get; set; } = "";

        // 2 = Envío a domicilio
        public bool EsEnvio => TipoEntrega == 2;
        public DateTime FechaRegistro { get; set; }
        public int? IdVentaCorregida { get; set; }
        public DateTime? FechaEdicion { get; set; }
        public string? NombreUsuarioEdicion { get; set; }
        public bool EstaEditada => FechaEdicion.HasValue;
    }
}
