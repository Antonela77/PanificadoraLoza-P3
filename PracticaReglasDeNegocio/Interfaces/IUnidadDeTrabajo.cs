using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces
{
    public interface IUnidadDeTrabajo
    {
        Task GuardarCambios();
    }
}
//coordina que todos los cambios se guarden juntos en una transacción.