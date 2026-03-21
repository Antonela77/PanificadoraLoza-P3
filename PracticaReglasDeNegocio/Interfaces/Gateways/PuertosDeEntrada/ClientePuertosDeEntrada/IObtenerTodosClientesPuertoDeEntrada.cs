using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada
{
    public interface IObtenerTodosClientesPuertoDeEntrada
    {
        Task Manejar(); // Este método se encargará de manejar la creación de un cliente,
                            // y no recibe parámetros porque los datos del cliente se obtendrán de otra manera (por ejemplo, desde un DTO o una solicitud HTTP).

    }
}
//cualquier clase que use esta interfaz debe tener un método llamado Handle
