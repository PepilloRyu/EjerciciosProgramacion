/*
 * Ejercicio 12
 * Realiza un programa que calcule la nota que hace falta sacar en el segundo
 * examen de la asignatura Programación para obtener la media deseada. Hay
 * que tener en cuenta que la nota del primer examen cuenta el 40% y la del
 * segundo examen un 60%.
 * Ejemplo 1:
 * Introduce la nota del primer examen: 7
 * ¿Qué nota quieres sacar en el trimestre? 8.5
 * Para tener un 8.5 en el trimestre necesitas sacar un 9.5 en el segundo examen.
 * Ejemplo 2:
 * Introduce la nota del primer examen: 8
 * ¿Qué nota quieres sacar en el trimestre? 7
 * Para tener un 7 en el trimestre necesitas sacar un 6.33 en el segundo examen.
*/

using System;

namespace Exercise12
{
    class exercise12
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Introduce la nota del primer examen");
            double primerNota = LeerEntrada();

            Console.WriteLine("¿Qué nota quieres sacar en el trimestre?");
            double notaDeseada = LeerEntrada();

            double notaNecesaria = (notaDeseada - (primerNota * 0.4)) / 0.6;
            if (notaNecesaria > 10 || notaNecesaria < 0 )
            {
                Console.WriteLine("No es posible");
            }
            else
            {
                Console.WriteLine($"Para tener un {notaDeseada} en el trimestre necesitas sacar un {notaNecesaria} en el segundo examen");
            }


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
