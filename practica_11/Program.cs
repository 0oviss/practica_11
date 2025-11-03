using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad1,edad2,edad3,mayor;
            Console.WriteLine("ingrese la primera edad");
            edad1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la segunda edad");
            edad2 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la tercera edad");
            edad3 = int.Parse(Console.ReadLine());
            if (edad1 >= edad2 && edad1 >= edad3)
            {
                Console.WriteLine(edad1 + " es la edad mayor");
            }
            else if (edad2 >= edad1 && edad2 >= edad3)
            {
                Console.WriteLine(edad2 + " es la edad mayor");
            }
            else
            {
                Console.WriteLine(edad3 + " es la edad mayor");
            }

        }
    }
}
