using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio
{
    public class ObtenerTodosUsuariosEnvoltorio: EnvoltorioBase
    {
        public List<UsuarioRespuestaDTO>? Usuarios { get; set; }
    }
}
