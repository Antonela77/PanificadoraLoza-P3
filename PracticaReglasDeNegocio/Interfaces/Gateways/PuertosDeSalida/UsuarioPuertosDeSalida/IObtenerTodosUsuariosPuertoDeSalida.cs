using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida
{
    public interface IObtenerTodosUsuariosPuertoDeSalida
    {
        ObtenerTodosUsuariosEnvoltorio UsuariosObtenidos { get; }
        Task Manejar(ObtenerTodosUsuariosEnvoltorio envoltorio);
    }
}
