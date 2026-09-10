using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.RecetaViewModels
{
    public class CrearRecetaViewModel
    {
        [Required(ErrorMessage = "El producto es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un producto.")]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "La unidad base es obligatoria.")]
        public string UnidadBase { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public decimal CantidadBase { get; set; }
        public bool PermiteDocena { get; set; }

        public List<IngredienteFormViewModel> Ingredientes { get; set; } = new();
    }

    public class IngredienteFormViewModel
    {
        public string Nombre { get; set; } = "";
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; } = "";
    }
}