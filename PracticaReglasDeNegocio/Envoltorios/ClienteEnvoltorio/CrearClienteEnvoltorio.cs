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
    public class CrearClienteEnvoltorio : EnvoltorioBase
    {
        public int IdCliente { get; set; } //si se creó bien el cliente, IdCliente va a contener el id
       
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; } //usa una lista de erroresde validacion estructuraada asi es mas facil saber que campo falló y porque

        // Nuevas propiedades para el caso de restauración
        public bool PuedeRestaurar { get; set; } = false;
        public int? ClienteEliminadoId { get; set; }
    }
}
//el presentador puede mostrar el cliente o los errores según loque corresponda
//el controlador puede devolver una respuesta adecuada