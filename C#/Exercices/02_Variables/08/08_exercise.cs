/*
 * Ejercicio 8
 * Escribe un programa que declare 5 variables de tipo char. A continuación, crea
 * otra variable como cadena de caracteres y asígnale como valor la concatenación 
 * de las anteriores 5 variables. Por último, muestra la cadena de caracteres
 * por pantalla ¿Qué problemas te encuentras? ¿cómo lo has solucionado?
*/

using System;

namespace Exercise08
{
    class exercise08
    {
        static void Main(string[] args)
        {
            char char1 = 'a';
            char char2 = 'e';
            char char3 = 'i';
            char char4 = 'o';
            char char5 = 'u';

            string cadena = Convert.ToString(char1) + Convert.ToString(char2) + Convert.ToString(char3) +
                            Convert.ToString(char4) + Convert.ToString(char5);

            Console.WriteLine($"Mi cadena es {cadena}");
        }
    }
}