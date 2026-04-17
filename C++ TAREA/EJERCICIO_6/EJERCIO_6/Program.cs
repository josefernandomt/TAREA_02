using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio, descuento, preciof;
            Console.WriteLine("INGRESE PRECIO DE CASACA");
            precio = double.Parse(Console.ReadLine());
            Console.WriteLine("EL DESCUENTO ES 25% DEL PRECIO");
            descuento = precio * 0.25;
            preciof = precio - descuento;

            Console.WriteLine("EL DESCUENTO DEL PRUDCTO ES " + descuento+" SOLES");
            Console.WriteLine("EL MONTO PAGAR ES  " + preciof + " SOLES");
        }
}

}