using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio
{
    public class ObtenerClientePorIdEnvoltorio : EnvoltorioBase
    {
        public int IdCliente { get; set; } // Identificador del cliente que se busca, se usa para buscar el cliente en la base de datos o repositorio
        public ClienteRespuestaDTO? Cliente { get; set; } // Contiene el cliente obtenido si la operación fue exitosa, de lo contrario será null.
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; } // Lista de errores de validación si los hay, puede ser null o una lista vacía si no hay errores por ejemplo si el cliente no existe


        public ObtenerClientePorIdEnvoltorio()
        {
            ErroresValidacion = new List<ValidacionErrorDTO>(); // inicializa la lista para que no sea null
        }                                                       // constructor que inicializa la lista ErroresValidacion
                                                               // para evitar que sea null y permitir agregar errores sin excepción NullReferenceException.

    }

}
