namespace PracticaReglasDeNegocio.DTOs.TipoProductoDTOs
{
    public class ActualizarTipoProductoSolicitud
    {
        // descripcion: null = no se toca; texto vacío = se borra la descripción
        public ActualizarTipoProductoSolicitud(int idTipoProducto, string tipoProd, string? descripcion = null)
        {
            IdTipoProducto = idTipoProducto;
            TipoProd = tipoProd;
            Descripcion = descripcion;
        }

        public int IdTipoProducto { get; set; }
        public string TipoProd { get; set; }
        public string? Descripcion { get; set; }
    }
}
