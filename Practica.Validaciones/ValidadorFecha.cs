using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Validaciones
{
    public class ValidadorFecha
    {
        public readonly DateTime _valor;
        public readonly string _nombreParametro;

        public ValidadorFecha(DateTime valor, string nombreParametro)
        {
            _valor = valor;
            _nombreParametro = nombreParametro;
        }

        public ValidadorFecha NoFutura()
        {
            if (_valor > DateTime.Now)
                throw new Exception($"{_nombreParametro} no puede ser una fecha futura.");

            return this;
        }
        public ValidadorFecha Obligatoria()
        {
            if (_valor == default)
                throw new Exception($"{_nombreParametro} es obligatoria.");

            return this;
        }
    }
}
