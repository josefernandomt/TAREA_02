using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double sueldo, aumento, pagof;
            Console.WriteLine("INGRESE MONTO DE SUELDO FIJO : ");
            sueldo = double.Parse(Console.ReadLine());
            aumento = sueldo * 0.15;
            pagof = sueldo + aumento;
            Console.WriteLine("EL PAGO FINAL ES  : " + pagof+ " SOLES");
            Console.WriteLine("EL 15 % DEL AUMENTO ES :" + aumento + " SOLES");

        }
    }
}
