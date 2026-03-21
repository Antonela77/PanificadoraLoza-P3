using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaRepositorio.Excepciones
{
    public class DBMySqlException : Exception
    { 
        public int Number { get; private set; } //significa el código de error traducido, por ejemplo, 401 para No autorizado, 503 para Servidor no disponible, etc.

        // Mensaje de error más claro que el de MySQL
        public string MessageError { get; private set; }

        // Constructor que recibe el número y el mensaje original del error de MySQL
        public DBMySqlException(int number, string message)
        {
            // Traduce algunos errores  de MySQL a mensajes más claros
            switch (number)
            {
                case 1045:
                    Number = 401; //No autorizado
                    MessageError = "Usuario o contraseña inválido.";
                    break;
                case 1042:
                    Number = 503; //Servidor no disponible
                    MessageError = "El servidor no es accesible.";
                    break;
                case 1049:
                    Number = 404; // No encontrado
                    MessageError = "La base de datos no existe.";
                    break;
                default:
                    // Para otros errores, se usan los valores originales
                    Number = number;
                    MessageError = message;
                    break;
            }

        }
    }
}
