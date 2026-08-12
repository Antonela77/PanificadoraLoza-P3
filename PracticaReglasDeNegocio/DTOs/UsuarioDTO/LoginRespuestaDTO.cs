namespace PracticaReglasDeNegocio.DTOs.UsuarioDTOs
{
    public class LoginRespuestaDTO
    {
        public LoginRespuestaDTO(int idUsuario, string nombreUsuario, string correo, int idRol, string token)
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            Correo = correo;
            IdRol = idRol;
            Token = token;
        }
        public int IdUsuario { get; }
        public string NombreUsuario { get; }
        public string Correo { get; }
        public int IdRol { get; }
        public string Token { get; }
    }
}