using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double preciotv, descuento;
            Console.WriteLine("INGRESE PRECIO DE TV : ");
            preciotv = double.Parse(Console.ReadLine());
            descuento = preciotv * 0.02;
            Console.WriteLine("PRECIO DE TV ES : " + preciotv + "Y EL DESCUENTO ES "+ descuento);
            Console.WriteLine("el 2% de su precio es  : " +descuento);

        }
    }
}
