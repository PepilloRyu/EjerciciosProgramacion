/*
 * Ejercicio 4
 * Realiza un conversor de euros a pesos. La cantidad en euros que se quiere
 * convertir deberá estar almacenada en una variable.
*/

using System;

namespace Exercise04
{
    class exercise04
    {
        static void Main(string[] args)
        {
            double euroValor = 22.5;
            int euroCantidad = 10;
            double pesos = euroValor * euroCantidad;
            Console.WriteLine($"Valor de euro {euroValor}");
            Console.WriteLine($"Cantidad de euros {euroCantidad}");
            Console.WriteLine($"Pesos  {pesos}");
        }
    }
}