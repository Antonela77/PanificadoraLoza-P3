using PracticaReglasDeNegocio.Envoltorios.ReporteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.ReporteControladores
{
    public interface IObtenerReporteControlador
    {
        Task<ReporteEnvoltorio> ObtenerReporte();
    }
}
