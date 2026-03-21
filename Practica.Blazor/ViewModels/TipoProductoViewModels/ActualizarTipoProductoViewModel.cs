using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.TipoProductoViewModels
{
    public class ActualizarTipoProductoViewModel
    {
        public int IdTipoProducto { get; set; }


        [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s]+$", ErrorMessage = "El nombre solo puede contener letras.")]
        [MinLength(3, ErrorMessage = "Debe tener al menos 3 caracteres.")]
        [MaxLength(30, ErrorMessage = "El tipo de producto no puede tener más de 30 caracteres.")]
        public string? TipoProducto { get; set; }
    }
}
