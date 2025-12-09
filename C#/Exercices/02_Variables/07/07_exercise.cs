/*
 * Ejercicio 7
 * Escribe un programa que declare variables de tipo char y de tipo String. Intenta
 * mostrarlas por pantalla todas juntas en la misma línea y con una sola sentencia
 * ¿es posible?
*/

using System;

namespace Exercise07
{
    class exercise07
    {
        static void Main(string[] args)
        {
            char caracter = 'a';

            string cadena = "Hola";
            Console.WriteLine(cadena + caracter);
        }
    }
}