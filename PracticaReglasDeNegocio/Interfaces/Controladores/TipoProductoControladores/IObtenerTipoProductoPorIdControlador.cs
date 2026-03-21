using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores
{
    public interface IObtenerTipoProductoPorIdControlador
    {
        Task<ObtenerTipoProductoPorIdEnvoltorio> ObtenerTipoProductoPorId(int IdTipoProducto);
    }
}
