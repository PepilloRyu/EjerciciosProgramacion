/*
 * Ejercicio 1
 * Escribe un programa en el que se declaren las variables enteras x e y. Asígnales
 * los valores 144 y 999 respectivamente. A continuación, muestra por pantalla
 * el valor de cada variable, la suma, la resta, la división y la multiplicación.
*/

using System;

namespace Exercise01
{
    class exercise01
    {
        static void Main(string[] args)
        {
            int x = 144;
            int y = 999;
            Console.WriteLine($"valor de x = {x}");
            Console.WriteLine($"valor de y = {y}");
            Console.WriteLine($"Suma  : {x + y}" );
            Console.WriteLine($"Resta : {x - y}");
            Console.WriteLine($"Multiplicacion : {x * y}");
            Console.WriteLine($"Division :{(float)x / y} ");
        }
    }
}