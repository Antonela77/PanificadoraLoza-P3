using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada
{
    public interface IObtenerTodosClientesPuertoDeEntrada
    {
        // Si soloEliminados es true trae los clientes borrados; si no, los activos
        Task Manejar(bool soloEliminados = false);
    }
}