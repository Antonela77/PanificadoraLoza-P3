using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.ClienteDTOs
{
    public class ClienteRespuestaDTO
    {
        public ClienteRespuestaDTO(int idCliente, string nombreCliente, string apellidoCliente, string dni, string direccion, string telefono, string correo)
        {
            IdCliente = idCliente;
            NombreCliente = nombreCliente;
            ApellidoCliente = apellidoCliente;
            Dni = dni;
            Direccion = direccion;
            Telefono = telefono;
            Correo = correo;
        }

        public int IdCliente { get;  }
        public string NombreCliente { get; }
        public string ApellidoCliente { get; }
        public string Dni { get;  }
        public string Direccion { get;  }
        public string Telefono { get; }
        public string Correo { get; }

    }


    /// DTO que representa la información de un cliente que se envía como respuesta 
    /// desde la capa de negocio al controlador o presentación.

}

