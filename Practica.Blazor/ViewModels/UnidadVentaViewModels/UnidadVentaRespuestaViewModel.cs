using Practica.Entidades.Enums;

namespace Practica.Blazor.ViewModels.UnidadVentaViewModels
{
    public class UnidadVentaRespuestaViewModel
    {
        public int IdUnidadVenta { get; set; }
        public int IdTipoProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public UnidadVentaTipo Unidad { get; set; }
        public decimal Precio { get; set; }

        // texto legible para mostrar en la UI — ej: "Docena — $5.500"
        public string Descripcion => $"{ObtenerNombreUnidad(Unidad)} — ${Precio:N0}";

        private static string ObtenerNombreUnidad(UnidadVentaTipo unidad) => unidad switch
        {
            UnidadVentaTipo.Unidad => "Unidad",
            UnidadVentaTipo.MediaDocena => "Media docena",
            UnidadVentaTipo.Docena => "Docena",
            UnidadVentaTipo.Kilo => "Kilo",
            _ => unidad.ToString()
        };
    }
}