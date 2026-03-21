using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Practica.Validaciones
{
    public class ValidadorCadena
    {
        public readonly string _valor;
        public readonly string _nombreParametro;

        public ValidadorCadena(string valor, string nombreParametro)
        {
            _valor = valor;
            _nombreParametro = nombreParametro;
        }

        public ValidadorCadena NotNullOrEmpty()
        {
            if (string.IsNullOrEmpty(_valor))
                throw new Exception($"{_nombreParametro} no puede ser nulo o vacío.");
            return this;


        }
        public ValidadorCadena MaxLength(int maximo)
        {
            if (_valor.Length > maximo)
                throw new Exception($"{_nombreParametro} no puede tener más de {maximo} caracteres.");
            return this;
        }

        public ValidadorCadena MinLength(int minimo)
        {
            if (_valor.Length < minimo)
                throw new Exception($"{_nombreParametro} no puede tener menos de {minimo} caracteres.");
            return this;


        }
        public ValidadorCadena InvalidEmail(string? mensaje = null)
        {
            if (string.IsNullOrWhiteSpace(_valor))
                throw new Exception(mensaje ?? $"El parámetro '{_nombreParametro}' no puede estar vacío.");

            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$");

            if (!emailRegex.IsMatch(_valor))
                throw new Exception(mensaje ?? $"{_nombreParametro} no es un correo válido.");
            return this;

        }
        public ValidadorCadena SoloNumeros()
        {
            if (!Regex.IsMatch(_valor, @"^[0-9]+$"))
                throw new Exception($"{_nombreParametro} solo puede contener números.");
            return this;
        }
    }
}
