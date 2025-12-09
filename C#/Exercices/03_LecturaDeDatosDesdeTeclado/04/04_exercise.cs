/*
 * Ejercicio 4
 * Escribe un programa que sume, reste, multiplique y divida dos números
 * introducidos por teclado.
*/

using System;

namespace Exercise04
{
    class exercise04
    {
        static void Main(string[] args)
        {
            double numero1 = LeerEntrada("Ingrese el primer numero");
            double numero2 = LeerEntrada("Ingrese el segundo numero");

            Console.WriteLine($"Suma : {numero1 + numero2}");
            Console.WriteLine($"Resta : {numero1 - numero2}");
            Console.WriteLine($"Multiplicacion : {numero1 * numero2}");
            Console.WriteLine($"Division : {numero1 / numero2}");

            static double LeerEntrada(string mensaje)
            {
                double entrada;
                while (true)
                {
                    Console.WriteLine(mensaje);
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