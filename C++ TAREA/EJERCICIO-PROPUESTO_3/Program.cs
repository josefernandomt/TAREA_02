using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Propuesto_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Conversor de temperatura 
            Console.WriteLine("Ingrese la temperatura en celsius:");
            double c = double.Parse(Console.ReadLine());
            double f = (c * 9.0 / 5.0) + 32;
            double k = c + 273.15;
            Console.WriteLine("Fahrenheit" + f);
            Console.WriteLine("kelvin:" + k);
        }
    }
}
