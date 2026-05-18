using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio
{
    public class CrearUsuarioEnvoltorio: EnvoltorioBase
    {
        public int IdUsuario { get; set; }
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; }
    }
}
