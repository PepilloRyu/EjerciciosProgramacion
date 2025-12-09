using System;

namespace Ejemplo02
{

    // Clase que actua como contenedor
    class GatoSimple
    {
        static void Main(string[] args)
        {

            // Se crea la instancia Solovino de la clase Gato 
            Gato Solovino = new Gato("Cafe","Barrio","Maculino",10,120.4);

            Console.WriteLine("Nombre : " + Solovino);
            Console.WriteLine("Color : " + Solovino.color);
            Console.WriteLine("Raza : " + Solovino.raza);
            Console.WriteLine("Sexo : " + Solovino.sexo);
            Console.WriteLine("Edad : " + Solovino.edad);
            Console.WriteLine("Peso : " + Solovino.peso);
            Solovino.maullar();
            Solovino.ronronear();
        }

        public class Gato
        {
            // Constructor (molde)
            public Gato(string Color, string Raza, string Sexo, int Edad, double Peso)
            {
                color = Color;
                raza = Raza;
                sexo = Sexo;
                edad = Edad;
                peso = Peso;
            }

            // Atributos
            public string color, raza, sexo;
            public int edad;
            public double peso;

            /* Metodos */

            // Gato maulla
            public void maullar()
            {
                Console.WriteLine("Miauuu");
            }
            
            // Gato ronronea
            public void ronronear()
            {
                Console.WriteLine("Grr");
            }

        }
    }
}