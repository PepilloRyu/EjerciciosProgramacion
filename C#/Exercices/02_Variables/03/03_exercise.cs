/*
 * Ejercicio 3
 * Crea las variables nombre, escuela y telefono y asígnales los valores correspondientes. 
 * Muestra los valores de esas variables por pantalla de tal forma que el
 * resultado del programa sea el mismo que en el ejercicio 2.
*/

using System;

namespace Exercise03
{
    class exercise03
    {
        static void Main(string[] args)
        {
            string nombre = "Jose Carlos Hernandez Martinez";
            string escuela = "Escuela Superior de Computo";
            string telefono = "5527569826";

            Console.WriteLine($"Nombre   : {nombre}");
            Console.WriteLine($"Escuela  : {escuela}");
            Console.WriteLine($"Telefono : {telefono}");
        }
    }
}