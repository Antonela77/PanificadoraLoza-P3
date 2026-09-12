using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.UsuarioViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [RegularExpression(@"^[^@\s]+@(gmail\.com(\.ar)?|yahoo\.com(\.ar)?|hotmail\.com(\.ar)?|outlook\.com(\.ar)?|live\.com(\.ar)?)$", ErrorMessage = "El correo electrónico no es válido.")]
        [MaxLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres.")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string Contraseña { get; set; }
    }
}