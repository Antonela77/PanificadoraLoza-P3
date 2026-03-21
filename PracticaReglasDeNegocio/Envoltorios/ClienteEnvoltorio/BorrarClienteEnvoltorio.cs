using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio
{
     
    
        public class BorrarClienteEnvoltorio : EnvoltorioBase
        {
            public int? IdClienteEliminado { get; set; } // Id del cliente eliminado si fue exitoso porque aolo necesita indicar si la operacion fue exitosa, no es necesario devolver un dto completo del cliente como en crear
           // public List<ValidacionErrorDTO>? ErroresValidacion { get; set; } // aca van los errores de validación si los hay
        }
    
}

