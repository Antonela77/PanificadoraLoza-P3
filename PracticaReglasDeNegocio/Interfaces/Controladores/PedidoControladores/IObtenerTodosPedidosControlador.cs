using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores
{
    public interface IObtenerTodosPedidosControlador
    {
        Task<ObtenerTodosPedidoEnvoltorio> ObtenerTodosPedido();
        //el parentesis esta vacío porque el método no recibe ningún parámetro
    }
}
