using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropiedadesAcceso
{
    public class Program
    {
        static void Main(string[] args)
        {
            Empleado Juan = new Empleado("Juan");

            /*
            Juan.SetSalario(1200);

            Console.WriteLine("El salario del empleado es: " + Juan.GetSalario
            */

            Juan.Salario = 1200;

            Juan.Salario += 500;

            Console.WriteLine("El salario del empleado es: " + Juan.Salario);


        }


    }
}
