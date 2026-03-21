namespace Practica.Validaciones;

public static class Validador
{
    public static ValidadorCadena Contra(string valor, string nombreParametro) 
        //lo que hace es devolver una nueva instancia de la clase ValidadorCadena
        //con los parametros que le pasamos
    {
        return new ValidadorCadena (valor, nombreParametro);
        //devuelve una nueva instancia de la clase ValidadorCadena 
    }
    public static ValidadorEntero Contra(int valor, string nombreParametro) //lo que hace es devolver una nueva instancia de la clase ValidadorCadena   con los parametros que le pasamos
    {
        return new ValidadorEntero(valor, nombreParametro);//devuelve una nueva instancia de la clase ValidadorCadena 
    }
    public static ValidadorFecha Contra(DateTime valor, string nombreParametro) //lo que hace es devolver una nueva instancia de la clase ValidadorCadena   con los parametros que le pasamos
    {
        return new ValidadorFecha(valor, nombreParametro);//devuelve una nueva instancia de la clase ValidadorCadena 
    }
}


