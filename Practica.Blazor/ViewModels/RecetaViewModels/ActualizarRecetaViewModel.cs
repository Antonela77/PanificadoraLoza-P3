using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.RecetaViewModels
{
    public class ActualizarRecetaViewModel
    {
        public int IdReceta { get; set; }

        [Required(ErrorMessage = "La unidad base es obligatoria.")]
        public string UnidadBase { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public decimal CantidadBase { get; set; }
        public bool PermiteDocena { get; set; }
    }
}