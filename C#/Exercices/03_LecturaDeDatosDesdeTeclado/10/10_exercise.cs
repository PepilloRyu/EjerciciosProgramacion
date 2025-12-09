/*
 * Ejercicio 10
 * Realiza un conversor de Mb a Kb.
*/

using System;

namespace Exercise10
{
    class exercise10
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese los Mb : ");
            int Mb = LeerEntrada();

            int Kb = Mb * 1024;

            Console.WriteLine($"Los {Mb} Megabytes son {Kb} Kilobytes");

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