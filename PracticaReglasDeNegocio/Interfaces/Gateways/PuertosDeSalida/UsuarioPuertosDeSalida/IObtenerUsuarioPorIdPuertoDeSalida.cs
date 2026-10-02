using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida
{
    public interface IObtenerUsuarioPorIdPuertoDeSalida
    {
        ObtenerUsuarioPorIdEnvoltorio UsuarioObtenido { get; }
        Task Manejar(ObtenerUsuarioPorIdEnvoltorio envoltorio);
    }
}
