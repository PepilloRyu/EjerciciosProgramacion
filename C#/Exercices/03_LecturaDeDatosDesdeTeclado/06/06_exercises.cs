/*
 * Ejercicio 6
 * Escribe un programa que calcule el área de un triangulo.
*/

using System;

namespace Exercise06
{
    class exercise06
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el valor de la base");
            double baseTriangulo = LeerEntrada();
            Console.WriteLine("Ingrese el valor de la altura");
            double alturaTriangulo = LeerEntrada();

            Console.WriteLine($"Base   :{baseTriangulo}");
            Console.WriteLine($"Altura : {alturaTriangulo}");
            Console.WriteLine($"Area   : {(baseTriangulo * alturaTriangulo) / 2}");

            static double LeerEntrada()
            {
                double numero;
                while (true)
                {
                    if (double.TryParse(Console.ReadLine(), out numero))
                    {
                        return numero;
                    }
                    Console.WriteLine("Numero invalido");
                }
            }
        }
    }
}