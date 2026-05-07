using Practica.Entidades.Enums;
using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.UnidadVentaViewModels
{
    public class CrearUnidadVentaViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar una unidad")]
        public UnidadVentaTipo Unidad { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a cero")]
        public decimal Precio { get; set; }
    }
}