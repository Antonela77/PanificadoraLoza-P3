using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada
{
    public interface IEliminarClientePuertoDeEntrada
    {
        Task Manejar(int idClienteAEliminar); // Este metodo va a manejar la eliminación de un cliente,
                                     // y recibe un parametro idClienteAEliminar que indica el id del cliente a eliminar.
    }
}
