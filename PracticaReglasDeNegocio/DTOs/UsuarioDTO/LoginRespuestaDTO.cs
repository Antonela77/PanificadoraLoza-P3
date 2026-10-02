namespace PracticaReglasDeNegocio.DTOs.UsuarioDTOs
{
    public class LoginRespuestaDTO
    {
        public LoginRespuestaDTO(int idUsuario, string nombreUsuario, string correo, int idRol, string token, string nombreRol)
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            Correo = correo;
            IdRol = idRol;
            Token = token;
            NombreRol = nombreRol;
        }
        public int IdUsuario { get; }
        public string NombreUsuario { get; }
        public string Correo { get; }
        public int IdRol { get; }
        public string Token { get; }
        public string NombreRol { get; }
    }
}