using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.ClienteDTOs
{
    public class CrearClienteSolicitudDTO
    {
        public string NombreCliente { get; set; }
        public string ApellidoCliente { get; set; } //agregué esto
        public string Dni { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string? Correo { get; set; }
    }
}
//DTO que se usa para la transferencia de datos cuando se va a crear un nuevo cliente
//transporta datos desde la capa de negocio al (controlador o presentador)