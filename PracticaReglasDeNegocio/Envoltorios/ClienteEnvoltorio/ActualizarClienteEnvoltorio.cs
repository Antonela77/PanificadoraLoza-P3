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
    public class ActualizarClienteEnvoltorio : EnvoltorioBase
    {
        public int IdCliente { get; set; }
        public ClienteRespuestaDTO? ClienteActualizado { get; set; }
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; } // aca van los errores de validación si los hay
    }
}
//si la actualización fue exitosa ClienteActualizado va a contener el cliente actualizado sino va a ser null