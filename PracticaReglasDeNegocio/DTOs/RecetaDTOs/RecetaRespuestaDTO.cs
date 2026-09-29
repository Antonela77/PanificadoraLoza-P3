namespace PracticaReglasDeNegocio.DTOs.RecetaDTOs
{
    public class RecetaRespuestaDTO
    {
        public RecetaRespuestaDTO(int idReceta, int idProducto, string nombreProducto,
            string unidadBase, decimal cantidadBase, List<IngredienteRespuestaDTO> ingredientes)
        {
            IdReceta = idReceta;
            IdProducto = idProducto;
            NombreProducto = nombreProducto;
            UnidadBase = unidadBase;
            CantidadBase = cantidadBase;
            Ingredientes = ingredientes;
        }

        public int IdReceta { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string UnidadBase { get; set; }
        public decimal CantidadBase { get; set; }
        public List<IngredienteRespuestaDTO> Ingredientes { get; set; }
    }
}