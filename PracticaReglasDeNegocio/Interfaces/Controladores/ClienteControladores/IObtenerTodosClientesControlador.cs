using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores
{

    public interface IObtenerTodosClientesControlador
    {
        Task<ObtenerTodosClientesEnvoltorio> ObtenerTodosClientes ();
        //el parentesis esta vacío porque el método no recibe ningún parámetro
    }
}
