using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //costo de un auto con impuesto
            Console.Write("Ingrese el costo inicial del auto:");
            double costo_i = double.Parse(Console.ReadLine());
            double impuesto = costo_i * 0.18;
            double costo_f = costo_i + impuesto;
            Console.WriteLine("El impuesto del auto es:" + impuesto);
            Console.WriteLine("El costo final del auto es:" + costo_f);
        }
    }
}
