using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double sueldofijo, venta1, venta2, venta3, comision, sueldofinal;

            console.WriteLine("Ingrese el sueldo fijo:");
            sueldofijo = double.Parce(Console.ReadLine());

            Console.WriteLine("Ingrese la venta 1:");
            venta1 = double.Parce(Console.ReadLine());

            Console.WriteLine("Ingrese la venta 2:");
            venta2 = double.Parce(Console.ReadLine());

            Console.WriteLine("Ingrese la venta 3:");
            venta3 = double.Parce(Console.ReadLine());

            comision = (venta1 + venta2 + venta3) * 0.10;
            sueldofinal = sueldofijo + comision;
            Console.WriteLine("La comision es: S/." + comision);
            Console.WriteLine("El sueldo final es: S/." + sueldofinal);

            Console.ReadKey();

        }
    }
}
