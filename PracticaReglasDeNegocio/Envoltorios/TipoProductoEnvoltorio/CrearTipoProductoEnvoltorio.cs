using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio
{
    public class CrearTipoProductoEnvoltorio :EnvoltorioBase
    {
        public int IdTipoProducto { get; set; } //si se creó bien el tipoproducto, IdProducto va a contener el id

        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; } //usa una lista de erroresde validacion estructuraada asi es mas facil saber que campo falló y porque
    }
}
