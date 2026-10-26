namespace PracticaReglasDeNegocio.DTOs.VentaDTOs
{
    public class EliminarVentaSolicitudDTO
    {
        public int IdVenta { get; set; }
        public int IdUsuario { get; set; }
        public string MotivoAnulacion { get; set; } = "";
    }
}
