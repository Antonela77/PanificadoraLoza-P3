namespace PracticaReglasDeNegocio.DTOs.RecetaDTOs
{
    public class CrearRecetaSolicitudDTO
    {
        public int IdProducto { get; set; }
        public string UnidadBase { get; set; }
        public decimal CantidadBase { get; set; }
        public bool PermiteDocena { get; set; }
        public List<CrearIngredienteSolicitudDTO> Ingredientes { get; set; } = new();
    }
}