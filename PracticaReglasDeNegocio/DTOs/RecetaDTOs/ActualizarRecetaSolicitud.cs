namespace PracticaReglasDeNegocio.DTOs.RecetaDTOs
{
    public class ActualizarRecetaSolicitudDTO
    {
        public int IdReceta { get; set; }
        public string UnidadBase { get; set; }
        public decimal CantidadBase { get; set; }
        public bool PermiteDocena { get; set; }
    }
}