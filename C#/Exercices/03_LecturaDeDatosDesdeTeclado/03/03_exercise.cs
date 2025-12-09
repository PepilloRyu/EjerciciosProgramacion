/*
 * Ejercicio 3
 * Realiza un conversor de pesetas a euros. La cantidad de pesetas que se quiere
 * convertir debe ser introducida por teclado.
*/

using System;

namespace Exercise02
{
    class exercise02
    {
        static void Main(string[] args)
        {
            double catidadEuros = LeerNumero("Ingrese la cantidad de euros : ");
            double valorEuros = LeerNumero("Ingrese el valor del euro : ");

            Console.WriteLine($"Cantidad de euros {catidadEuros}");
            Console.WriteLine($"Cantidad de euros {valorEuros}");

            double total = catidadEuros * valorEuros;

            Console.WriteLine($"La cantidad total es de {total}");

            static double LeerNumero(string mensaje)
            {
                double numero;
                while (true)
                {
                    Console.WriteLine(mensaje);
                    if (double.TryParse(Console.ReadLine(), out numero))
                    {
                        return numero;
                    }
                    Console.WriteLine("Número inválido. Intente nuevamente.");
                }
            }
        }
    }
}