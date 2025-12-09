/*
 * Ejercicio 11
 * Realiza un conversor de Kb a Mb.
*/

using System;

namespace Exercise10
{
    class exercise10
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese los Kb : ");
            int Kb = LeerEntrada();

            double Mb = Kb / 1024.0;

            Console.WriteLine($"Los {Kb} Kilobytes son {Mb} Megabytes");

            static int LeerEntrada()
            {
                int entrada;
                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out entrada))
                    {
                        return entrada;
                    }
                    Console.WriteLine("Numero invalido");
                }
            }
        }
    }
}