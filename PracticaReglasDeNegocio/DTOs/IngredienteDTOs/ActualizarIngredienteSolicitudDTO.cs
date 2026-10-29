namespace PracticaReglasDeNegocio.DTOs.RecetaDTOs
{
    public class ActualizarIngredienteSolicitudDTO
    {
        public int IdIngrediente { get; set; }
        public string Nombre { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; }
    }
}