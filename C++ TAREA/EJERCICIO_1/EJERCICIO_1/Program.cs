using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double decidad, gravedad, altura, presion;

            Console.WriteLine("INGRESE DENSIDAS : ");
            decidad = double.Parse(Console.ReadLine());

            Console.WriteLine("INGRESE ALTURA :  ");
            altura = double.Parse(Console.ReadLine());

            Console.WriteLine("INGRESE GRAVEDAD : ");
            gravedad = double.Parse(Console.ReadLine());

            presion = decidad * gravedad * altura;

            Console.WriteLine("EL ´PERIMETRO ES : " + presion);


        }
    }
}
