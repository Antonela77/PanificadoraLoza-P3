namespace PracticaReglasDeNegocio.DTOs.TipoProductoDTOs
{
    public class TipoProductoRespuestaDTO
    {
        public TipoProductoRespuestaDTO(int idTipoProducto, string tipoProd, string? descripcion = null, int cantidadUnidades = 0)
        {
            IdTipoProducto = idTipoProducto;
            TipoProd = tipoProd;
            Descripcion = descripcion;
            CantidadUnidades = cantidadUnidades;
        }

        public int IdTipoProducto { get; set; }
        public string TipoProd { get; set; }
        public string? Descripcion { get; set; }
        public int CantidadUnidades { get; set; }
    }
}