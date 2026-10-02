using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada
{
    public interface IObtenerUsuarioPorIdPuertoDeEntrada
    {
        Task Manejar(int idUsuario);
    }
}
