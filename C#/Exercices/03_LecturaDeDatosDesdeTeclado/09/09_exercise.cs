/*
 * Ejercicio 9
 * Escribe un programa que calcule el volumen de un cono según la fórmula V =(1/3)(πr2h)
*/

using System;

namespace Exercise09
{
    class exercise09
    {
        static void Main(string[] args)
        {
            double pi = Math.PI;
            Console.WriteLine("Ingrese el radio : ");
            double radio = LeerEntrada();

            Console.WriteLine("Ingrese el valor de la altura");
            double altura = LeerEntrada();

            double volumen = (1.0 / 3.0) * pi * Math.Pow(radio, 2) * altura;


            Console.WriteLine($"El volumen es de {volumen}");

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