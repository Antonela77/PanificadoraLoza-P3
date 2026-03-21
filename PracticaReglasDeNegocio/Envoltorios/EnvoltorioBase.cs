using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios
{
    public class EnvoltorioBase
    {
        public List<ValidacionErrorDTO> Errores { get; set; } = [];// Lista de errores que pueden ocurrir durante el procesamiento de la solicitud
        //[] significa 
        public string? Mensaje { get; set; } // Mensaje que puede contener información adicional sobre el resultado del procesamiento
        //? porque puede que no se produzcan errores o mensajes en algunos casos
        //comunica errores de validación o de negocio al controlador o presentador
    }
}
