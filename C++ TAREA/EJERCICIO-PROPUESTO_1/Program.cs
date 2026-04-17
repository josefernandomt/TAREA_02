using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Propuesto_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Costo total del alquiler de una casa 
            Console.Write("Ingrese el numero de habitaciones:");
            double habitaciones = double.Parse(Console.ReadLine());
            Console.Write("Ingrese el numero de baños:");
            double baños = double.Parse(Console.ReadLine());
            Console.Write("Ingrese el numero de patios:");
            double patios = double.Parse(Console.ReadLine());
            double total = (habitaciones * 30) + (baños * 10) + (patios * 15);
            Console.WriteLine("El pago total es:" + total);
        }
    }
}
