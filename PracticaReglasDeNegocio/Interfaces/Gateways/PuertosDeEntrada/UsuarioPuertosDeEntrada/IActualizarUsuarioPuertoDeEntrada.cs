using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada
{
    public interface IActualizarUsuarioPuertoDeEntrada
    {
        Task Manejar(ActualizarUsuarioSolicitudDTO solicitud);
    }
}
