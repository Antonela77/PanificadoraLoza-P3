namespace PracticaReglasDeNegocio.DTOs.RecetaDTOs
{
    public class IngredienteRespuestaDTO
    {
        public IngredienteRespuestaDTO(int idIngrediente, int idReceta, string nombre,
            decimal cantidad, string unidad)
        {
            IdIngrediente = idIngrediente;
            IdReceta = idReceta;
            Nombre = nombre;
            Cantidad = cantidad;
            Unidad = unidad;
        }

        public int IdIngrediente { get; set; }
        public int IdReceta { get; set; }
        public string Nombre { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; }
    }
}