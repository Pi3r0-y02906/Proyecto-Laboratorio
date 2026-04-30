using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_lab_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese su nombre: ");
            string name = (Console.ReadLine());

            Console.WriteLine("Hola {0}, bienvenido a esta clase", name);
        }
    }
}
