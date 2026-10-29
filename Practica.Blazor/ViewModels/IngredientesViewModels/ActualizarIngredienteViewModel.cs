using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.RecetaViewModels
{
    public class ActualizarIngredienteViewModel
    {
        public int IdIngrediente { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public decimal Cantidad { get; set; }

        [Required(ErrorMessage = "La unidad es obligatoria.")]
        public string Unidad { get; set; }
    }
}