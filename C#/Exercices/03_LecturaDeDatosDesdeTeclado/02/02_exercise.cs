/*
 * Ejercicio 2
 * Realiza un conversor de euros a pesos. La cantidad de euros que se quiere
 * convertir debe ser introducida por teclado.
*/

using System;

namespace Exercise02
{
    class exercise02
    {
        static void Main(string[] args)
        {
            double catidadPesos = LeerNumero("Ingrese la cantidad de pesos : ");
            double valorEuros = LeerNumero("Ingrese el valor del euro : ");

            Console.WriteLine($"Cantidad de pesos {catidadPesos}");
            Console.WriteLine($"Cantidad de euros {valorEuros}");

            double total = catidadPesos * valorEuros;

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