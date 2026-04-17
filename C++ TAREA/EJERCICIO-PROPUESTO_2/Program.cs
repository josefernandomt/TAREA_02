using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Propuesto_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Factura de consumo electrico con IGV
            Console.WriteLine("Ingrese el consumo de KWh:");
            double KWh = double.Parse(Console.ReadLine());
            double subtotal = 5 +(KWh * 0.55);
            double igv = subtotal * 0.18;
            double total = igv + subtotal;
            Console.WriteLine("Subtotal:" +subtotal);
            Console.WriteLine("IGV:" +igv);
            Console.WriteLine(" Total a pagar:" +total);

        }
    }
}
