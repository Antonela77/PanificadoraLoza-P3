using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.TipoProductoDTOs
{
    public class CrearTipoProductoSolicitudDTO
    {
        public CrearTipoProductoSolicitudDTO(string tipoProd)
        {
            TipoProd = tipoProd;
        }

        public string TipoProd { get; set; }
    }
}
