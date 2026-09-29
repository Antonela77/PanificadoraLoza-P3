namespace PracticaReglasDeNegocio.DTOs.TipoProductoDTOs
{
    public class CrearTipoProductoSolicitudDTO
    {
        public CrearTipoProductoSolicitudDTO(string tipoProd, string? descripcion = null)
        {
            TipoProd = tipoProd;
            Descripcion = descripcion;
        }

        public string TipoProd { get; set; }
        public string? Descripcion { get; set; }
    }
}