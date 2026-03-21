using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Validaciones
{
    public class ValidadorEntero
    {
        public readonly int _valor;
        public readonly string _nombreParametro;

        public ValidadorEntero(int valor, string nombreParametro)
        {
            _valor = valor;
            _nombreParametro = nombreParametro;
        }

        public ValidadorEntero MayorQueCero()
        {
            if (_valor <= 0)
                throw new Exception($"{_nombreParametro} debe ser mayor que cero.");

            return this;
        }

        public ValidadorEntero NoNegativo()
        {
            if (_valor < 0)
                throw new Exception($"{_nombreParametro} no puede ser negativo.");

            return this;
        }
        // Validar mínimo
        public ValidadorEntero Min(int minimo)
        {
            if (_valor < minimo)
                throw new Exception($"{_nombreParametro} debe ser como mínimo {minimo}.");
            return this;
        }

        // Validar máximo
        public ValidadorEntero Max(int maximo)
        {
            if (_valor > maximo)
                throw new Exception($"{_nombreParametro} debe ser como máximo {maximo}.");
            return this;
        }
    }
}
