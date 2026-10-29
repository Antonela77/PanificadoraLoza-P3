using Practica.Entidades.Comun;

namespace Practica.Entidades.Entidades
{
    public class IngredienteReceta : EntidadComun
    {
        public int IdReceta { get; set; }
        public string Nombre { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; }
        public Receta? Receta { get; set; }
    }
}