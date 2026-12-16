using Practica.Entidades.Comun;

namespace Practica.Entidades.Entidades
{
    public class Cliente : EntidadComun
    {
        public string Dni { get; set; } 
        public string NombreCliente { get; set; }
        public string ApellidoCliente { get; set; } //agregue esto
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string? Correo { get; set; }
    }
}
