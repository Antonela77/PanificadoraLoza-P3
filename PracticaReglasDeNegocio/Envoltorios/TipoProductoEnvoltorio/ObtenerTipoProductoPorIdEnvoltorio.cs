using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio
{
    public class ObtenerTipoProductoPorIdEnvoltorio : EnvoltorioBase
    {
        public int IdTipoProducto { get; set; } // Identificador del Tipoproducto que se busca, se usa para buscar el tipo en la base de datos o repositorio
        public TipoProductoRespuestaDTO? TipoProducto { get; set; } // Contiene el tipo de producto obtenido si la operación fue exitosa, de lo contrario será null.
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; } // Lista de errores de validación si los hay, puede ser null o una lista vacía si no hay errores por ejemplo si el Tipo de prod no existe


        public ObtenerTipoProductoPorIdEnvoltorio()
        {
            ErroresValidacion = new List<ValidacionErrorDTO>(); // inicializa la lista para que no sea null
        }                                                       // constructor que inicializa la lista ErroresValidacion
                                                                // para evitar que sea null y permitir agregar errores sin excepción NullReferenceException

    }
}
