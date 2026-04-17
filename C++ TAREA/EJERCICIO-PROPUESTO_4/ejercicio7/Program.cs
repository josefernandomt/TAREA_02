using System;
using System.Activities;
using System.Activities.Statements;
using System.Linq;

namespace ejercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precioAuto, impuesto, preciofinal;
            Console.WriteLine("Ingrese el precio inicial del auto:");
            precioAuto = double.Parse(Console.ReadLine());

            impuesto = precioAuto * 0.18;
            preciofinal = precioAuto + impuesto;

            Console.WriteLine("El impuesto es: s/." + impuesto);
            Console.WriteLine("El precio final del auto es: S/." + preciofinal);
            Console.ReadKey();

        }
    }
}
