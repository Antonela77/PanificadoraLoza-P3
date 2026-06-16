using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.TipoProductoViewModels
{
    public class CrearTipoProductoViewModel
    {
        [Required(ErrorMessage = "El tipo de producto es obligatorio.")]
        [MinLength(3, ErrorMessage = "Debe tener al menos 3 caracteres.")]
        [MaxLength(30, ErrorMessage = "Debe tener como máximo 30 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s]+$", ErrorMessage = "El tipo de producto solo puede contener letras.")]
        public string TipoProducto { get; set; }
        public string? Descripcion { get; set; }

    }
}
