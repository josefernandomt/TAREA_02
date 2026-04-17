using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double habitaciones, baños, patios, pagofinal;

            Console.WriteLine("Ingrese cantidad de habitaciones:");
            habitaciones = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese cantidad de baños:");
            baños = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese cantidad de patios:");
            patios = double.Parse(Console.ReadLine());

            pagofinal = (habitaciones * 30) + (baños * 10) + (patios * 15);
            Console.WriteLine("el pago final por alquilar la casa es: S/." + pagofinal);

            Console.ReadKey();

        }
    }
}
