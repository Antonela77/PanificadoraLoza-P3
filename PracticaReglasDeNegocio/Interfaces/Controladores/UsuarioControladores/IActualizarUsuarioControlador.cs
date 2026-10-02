using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores
{
    public interface IActualizarUsuarioControlador
    {
        Task<ActualizarUsuarioEnvoltorio> ActualizarUsuario(ActualizarUsuarioSolicitudDTO solicitud);
    }
}
