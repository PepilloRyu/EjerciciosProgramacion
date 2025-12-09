/*
 * Ejercicio 5
 * Realiza un conversor de pesos a euros. La cantidad en pesetas que se quiere
 * convertir deberá estar almacenada en una variable.
*/

using System;

namespace Exercise05
{
    class exercise05
    {
        static void Main(string[] args)
        {
            int pesoValor = 1;
            int pesoCantidad = 10;
            double euros = pesoValor * pesoCantidad;
            Console.WriteLine($"Valor del peso {pesoValor}");
            Console.WriteLine($"Cantidad de pesos {pesoCantidad}");
            Console.WriteLine($"Euros  {euros}");
        }
    }
}