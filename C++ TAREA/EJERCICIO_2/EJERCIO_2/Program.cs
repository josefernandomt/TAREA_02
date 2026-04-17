using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCIO_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double soles, dolares;
            double tcanbio = 3.34;
            Console.WriteLine("Ingrese monto en soles:  ");
            soles = double.Parse(Console.ReadLine());
            Console.WriteLine("El tipo de canbio actual es 3.34 :  ");


            dolares = soles / tcanbio;

            Console.WriteLine("EL MONTO EN DOLARES ES : "+dolares.ToString("f2"));

        }
    }
}
