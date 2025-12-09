/*
 * Ejercicio 7
 * Escribe un programa que calcule el total de una factura a partir de la base
 * imponible.
*/

using System;

namespace Exercise07
{
    class exercise07
    {
        static void Main(string[] args)
        {
            double iva = 0.16;

            Console.WriteLine("Ingrese el precio");
            double precio = LeerEntrada();

            double total = (iva * precio) + precio;
            Console.WriteLine($"Total : {total}");
            static double LeerEntrada()
            {
                double entrada;
                while (true)
                {
                    if (double.TryParse(Console.ReadLine(), out entrada))
                    {
                        return entrada;
                    }
                    Console.WriteLine("Numero invalido");
                }
            } 
        }
    }
}