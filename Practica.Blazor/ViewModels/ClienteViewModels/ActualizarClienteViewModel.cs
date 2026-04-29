using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.ClienteViewModels
{
    public class ActualizarClienteViewModel
    {
        public int IdCliente { get; set; }

        [MinLength(3, ErrorMessage = "Debe tener al menos 3 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s]+$", ErrorMessage = "El nombre solo puede contener letras.")]
        [MaxLength(30, ErrorMessage = "El nombre no puede tener más de 30 caracteres.")]
        public string? NombreCliente { get; set; }

        [MinLength(3, ErrorMessage = "Debe tener al menos 3 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s]+$", ErrorMessage = "El apellido solo puede contener letras.")]
        [MaxLength(30, ErrorMessage = "El apellido no puede tener más de 30 caracteres.")]
        public string? ApellidoCliente { get; set; }

        [RegularExpression("^[0-9]+$", ErrorMessage = "El DNI solo puede contener números.")]
        [StringLength(8, MinimumLength = 7, ErrorMessage = "El DNI debe tener entre 7 y 8 dígitos.")]
        public string? Dni { get; set; }


        [MinLength(5, ErrorMessage = "Debe tener al menos 5 caracteres.")]
        [MaxLength(80, ErrorMessage = "Debe tener como máximo 80 caracteres.")]
        public string? Direccion { get; set; }


        [RegularExpression("^[0-9]+$", ErrorMessage = "El teléfono solo puede contener números.")]
        [StringLength(15, MinimumLength = 7, ErrorMessage = "El teléfono debe tener entre 7 y 15 dígitos.")]
        public string? Telefono { get; set; }


        [RegularExpression(@"^[^@\s]+@(gmail\.com(\.ar)?|yahoo\.com(\.ar)?|hotmail\.com(\.ar)?|outlook\.com(\.ar)?|live\.com(\.ar)?)$",
        ErrorMessage = "El correo electrónico no es válido.")]
        [MaxLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres.")]
        public string? Correo { get; set; }

        
    }
}
