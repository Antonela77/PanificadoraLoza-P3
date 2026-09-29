namespace PracticaReglasDeNegocio.DTOs.RecetaDTOs
{
    public class CrearIngredienteSolicitudDTO
    {
        public int IdReceta { get; set; }
        public string Nombre { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; }
    }
}