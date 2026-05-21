using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Par_o_impar
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Porfavor ingrese el numero");
            double numero = double.Parse(Console.ReadLine());

            if (numero % 2 == 0)
            {
                Console.WriteLine("El numero es par");

            }
            else if (numero % 2== 0)
            {

                Console.WriteLine("El numero es reiduo 0");

            }
            else
            {
                Console.WriteLine("El numero es impar");
            }
        }
    }
}
