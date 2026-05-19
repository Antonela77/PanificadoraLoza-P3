using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.RecetaViewModels
{
    public class CrearRecetaViewModel
    {
        [Required(ErrorMessage = "El producto es obligatorio.")]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "La unidad base es obligatoria.")]
        public string UnidadBase { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public decimal CantidadBase { get; set; }
    }
}