using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //sueldo con comision del 10%
            Console.Write("Ingrese el sueldo fijo:");
            double sueldo_fijo = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la venta 1:");
            double venta1 = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la venta 2:");
            double venta2 = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la venta 3:");
            double venta3 = double.Parse(Console.ReadLine());
            double comision = (venta1 + venta2 + venta3) * 0.10;
            double sueldo_final = sueldo_fijo + comision;
            Console.WriteLine("Comision:" + comision);
            Console.WriteLine("Sueldo final:" + sueldo_final);

        }
    }
}
