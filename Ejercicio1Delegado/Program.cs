using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1Delegado
{
    internal class Program
    {

        public delegate bool ValidarNumero(int x);

        //Crear método para la validación 'Mayor a Cero'

       public static bool MayorACero(int n)
        {
            return n > 0;
        }
        static void Main(string[] args)
        {
            ValidarNumero validate = MayorACero;

            Console.WriteLine(validate(3));
        }
    }
}
