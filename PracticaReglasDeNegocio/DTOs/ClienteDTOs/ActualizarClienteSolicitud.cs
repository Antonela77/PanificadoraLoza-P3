using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.ClienteDTOs
{
    public class ActualizarClienteSolicitud
    {
        public ActualizarClienteSolicitud(int idCliente, string? nombreCliente, string? dni, string? direccion, string? telefono, string? correo)
        {
            IdCliente = idCliente;
            NombreCliente = nombreCliente;
            Dni = dni;
            Direccion = direccion;
            Telefono = telefono;
            Correo = correo;
        }

        public int IdCliente { get;  }
            public string? NombreCliente { get; }
            public string? Dni { get;}
            public string? Direccion { get; }
            public string? Telefono { get; }
            public string? Correo { get;  }
        
    }
}
