using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio
{
    public class ObtenerTodosClientesEnvoltorio : EnvoltorioBase
    {
        public List<ClienteRespuestaDTO>? Clientes { get; set; } = new List<ClienteRespuestaDTO>();
        // Esta propiedad contendrá una lista de clientes obtenidos, si la operación fue exitosa.
        //Cada vez que se cree un objeto de esta clase la lista Clientes nunca sera null sino que va a devolver una lista vacía si no hay clientes
    }
}
