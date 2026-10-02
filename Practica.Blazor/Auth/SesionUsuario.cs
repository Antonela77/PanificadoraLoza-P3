namespace Practica.Blazor.Auth
{
    public class SesionUsuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Correo { get; set; }
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
        public string Token { get; set; }
        public bool EstaLogueado { get; set; }
    }
}