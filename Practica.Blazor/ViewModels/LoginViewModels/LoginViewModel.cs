using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.UsuarioViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9\-]+(\.[a-zA-Z0-9\-]+)*\.[a-zA-Z]{2,}$",
    ErrorMessage = "El correo debe tener un formato válido")]
        [MaxLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres.")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string Contraseña { get; set; }
    }
}