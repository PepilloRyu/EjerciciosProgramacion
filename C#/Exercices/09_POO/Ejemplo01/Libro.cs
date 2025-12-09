using System;

namespace Ejemplo01
{
    // Clase que actua como contenedor
    class PruebaLibro
    {
        static void Main(string[] args)
        {

            // Creamos la instancia Principito de la clase Libro donde llama al constrcutor Libro
            Libro Principito = new Libro("1234","Principito","Pedro",10);


            Console.WriteLine("IBSM: " + Principito.Ibsm);
            Console.WriteLine("Mi libro es :" + Principito.Nombre);
            Console.WriteLine("Paginas : " + Principito.NumeroDePaginas);
            Console.WriteLine("Autor:" + Principito.Autor );
        }
        

        // Definir una clase con sus atributos
        public class Libro
        {

            // El constructor (molde) 
            public Libro(string ibsm, string nombre, string autor, int numeroDePaginas)
            {
                ibsm = Ibsm;
                nombre = Nombre;
                autor = Autor;
                numeroDePaginas = NumeroDePaginas;
            }


            // Atributos
            public string Ibsm;
            public string Nombre;
            public string Autor;
            public int NumeroDePaginas;


        }
    } 
}