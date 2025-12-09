/*
 * Ejercicio 8
 * Escribe un programa que calcule el salario semanal de un empleado en base a
 * las horas trabajadas, a razón de 12 euros la hora.
*/

using System;

namespace Exercise08
{
    class exercise08
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese las horas trabajadas:");
            int horasTrabajadas = LeerEntrada();

            int salario = horasTrabajadas * 12;

            Console.WriteLine($"Salario : {salario}");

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