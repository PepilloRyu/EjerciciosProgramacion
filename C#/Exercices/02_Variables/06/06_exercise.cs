/*
 * Ejercicio 6
 * Escribe un programa que calcule el total de una factura a partir de la base
 * imponible (precio sin IVA). La base imponible estará almacenada en una
 * variable.
*/

using System;

namespace Exercise06
{
    class exercise06
    {
        static void Main(string[] args)
        {
            double iva = 0.16;
            double costo = 10.0;
            double total = costo + (iva * costo);
            Console.WriteLine($"Total : {total}");
        }
    }
}