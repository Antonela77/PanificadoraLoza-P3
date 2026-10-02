using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Seguridad;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PracticaRepositorio.Seguridad
{
    public class JwtServicio : IJwtServicio
    {
        private readonly IConfiguration _config;

        public JwtServicio(IConfiguration config)
        {
            _config = config;
        }

        public string GenerarToken(Usuarios usuario)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, usuario.IdRol == 1 ? "Admin" : "Empleado"),
                new Claim("IdRol", usuario.IdRol.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(double.Parse(_config["Jwt:ExpirationHours"])),
                signingCredentials: credenciales
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}