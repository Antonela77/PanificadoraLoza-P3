using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio
{
    public class ObtenerTodosTipoProductoEnvoltorio : EnvoltorioBase
    {
        public List<TipoProductoRespuestaDTO>? TiposProductos { get; set; } = new List<TipoProductoRespuestaDTO>();
        // Esta propiedad contendrá una lista de tipos obtenidos, si la operación fue exitosa.
        //Cada vez que se cree un objeto de esta clase la lista TiposProductos nunca sera null sino que va a devolver una lista vacía si no hay tipos
    }
}
