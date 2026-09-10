namespace Practica.Blazor.ViewModels.RecetaViewModels
{
    public class RecetaRespuestaViewModel
    {
        public int IdReceta { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string UnidadBase { get; set; }
        public decimal CantidadBase { get; set; }
        public bool PermiteDocena { get; set; }
        public List<IngredienteRespuestaViewModel> Ingredientes { get; set; } = new();
    }
}