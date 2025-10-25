using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ptractica3Arrays_Listas
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string input;
            int inputLenght;
            char[] charName;
            string reversedName;


            //programa que pida tu nombre, lo almacene en un array de char invertido
            //  para luego almacenarlo en un string
            //y poder imprimirlo invertido en al consola.
            Console.WriteLine("Ingrese su nombre:");
            input = Console.ReadLine();

            inputLenght = input.Length;
            charName = new char[inputLenght];
            charName = input.ToCharArray();
            Array.Reverse(charName);
            reversedName = new string(charName);
            Console.WriteLine("Su nombre invertido es: " + reversedName);
        }
    }
}
