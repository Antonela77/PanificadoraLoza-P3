using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.UsuarioViewModels
{
    public class CrearUsuarioViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "El nombre de usuario debe tener entre 3 y 50 caracteres.")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9\-]+(\.[a-zA-Z0-9\-]+)*\.[a-zA-Z]{2,}$",
    ErrorMessage = "El correo debe tener un formato válido")]
        [MaxLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres.")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [MinLength(6,
            ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string Contraseña { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debés repetir la contraseña.")]
        [Compare(nameof(Contraseña), ErrorMessage = "Las contraseñas no coinciden.")]
        public string RepetirContraseña { get; set; } = string.Empty;

        // Siempre se crea como Empleado (el administrador ya existe)
        public int IdRol { get; set; } = 2;
    }
}