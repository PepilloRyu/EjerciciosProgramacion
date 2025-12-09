/*
 * Ejercicio 1
 * Realiza un programa que pida dos números y que luego muestre el resultado
 * de su multiplicación.
*/

using System;

namespace Exercise01
{
    class exercise01
    {
        static void Main(string[] args)
        {

            int numero1 = LeerEntero("Ingrese el primer número: ");
            int numero2 = LeerEntero("Ingrese el segundo número: ");


            int resultado = numero1 * numero2;
            Console.WriteLine($"\n{numero1} × {numero2} = {resultado}");


            static int LeerEntero(string mensaje)
            {
                int numero;
                while (true)
                {
                    Console.Write(mensaje);
                    if (int.TryParse(Console.ReadLine(), out numero))
                    {
                        return numero;
                    }
                    Console.WriteLine("Número inválido. Intente nuevamente.");
                }
            }
        }
    }
}