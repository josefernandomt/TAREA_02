using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double metros, centimetro;
            Console.WriteLine("INGRESE METROS DE LARGO DE PARED : ");
            metros = double.Parse(Console.ReadLine());
            centimetro = metros * 100;
            Console.WriteLine(metros + " MTS");
            Console.WriteLine("LA MEDIDA EN CENTIMEROS ES : " + centimetro +"CM");
        }
    }
}
