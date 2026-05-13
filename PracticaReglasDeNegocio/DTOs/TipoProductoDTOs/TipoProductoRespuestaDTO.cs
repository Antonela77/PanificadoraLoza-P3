namespace PracticaReglasDeNegocio.DTOs.TipoProductoDTOs
{
    public class TipoProductoRespuestaDTO
    {
        public TipoProductoRespuestaDTO(int idTipoProducto, string tipoProd, string? descripcion = null)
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