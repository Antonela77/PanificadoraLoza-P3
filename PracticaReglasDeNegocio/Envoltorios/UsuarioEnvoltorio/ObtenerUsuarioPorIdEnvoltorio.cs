using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio
{
    public class ObtenerUsuarioPorIdEnvoltorio: EnvoltorioBase
    {
        public UsuarioRespuestaDTO? Usuario { get; set; }
    }
}
