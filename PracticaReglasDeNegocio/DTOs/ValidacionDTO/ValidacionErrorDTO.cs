using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.ValidacionDTO
{
    public class ValidacionErrorDTO
    {
        public string? PropertyName { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
//DTO que se usa para guardar y devolver los errores detectado cuando se valida un DTO
//transporta esos errores al presentador para mostrar al usuario
//basicamente contiene¿ los errores de validacion