using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lambdas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //OperacionesMatematicas operaciones = new OperacionesMatematicas(num => num * num);
            //OperacionesMatematicas operaciones = new OperacionesMatematicas((num1, num2) => num1 + num2);
            //Console.WriteLine(operaciones(4,6));

            //List<int> numeros = new List<int> { 1, 2, 3, 4, 4, 5, 6, 7, 8, 9 };

            //List<int> numerosPares = numeros.FindAll(i => i % 2 == 0);

            //foreach (int numero in numerosPares) Console.WriteLine(numero);
            /*
            numerosPares.ForEach(numero => { 
                Console.WriteLine("EL NUMERO ES");
                Console.WriteLine(numero);
                });
            */

            Personas P1 = new Personas();
            P1.Nombre = "Juana";
            P1.Edad = 8;

            Personas P2 = new Personas();
            P2.Nombre = "María";
            P2.Edad = 7;


            ComparaPersonas comparaEdad = (persona1, persona2) => persona1 == persona2;

            Console.WriteLine(comparaEdad(P1.Edad, P2.Edad));

        }

        //public delegate int OperacionesMatematicas(int numero);
        //public delegate int OperacionesMatematicas(int numero1, int numero2);
        /*
        public static int Cuadrado(int num)
        {
            return num * num;
        }
        */

        public delegate bool ComparaPersonas(int edad1, int edad2);

        public static int Suma(int num1, int num2)
        {
            return num1 * num2;
        }
    }
}
