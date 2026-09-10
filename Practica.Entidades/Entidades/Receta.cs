using Practica.Entidades.Comun;

namespace Practica.Entidades.Entidades
{
    public class Receta : EntidadComun
    {
        public int IdProducto { get; set; }
        public string UnidadBase { get; set; }
        public decimal CantidadBase { get; set; }
        public bool PermiteDocena { get; set; }
        public Producto? Producto { get; set; }
        public ICollection<IngredienteReceta> Ingredientes { get; set; } = new List<IngredienteReceta>();
    }
}