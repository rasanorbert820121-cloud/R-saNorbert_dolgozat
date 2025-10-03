using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.Feladat
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Add meg az Első számot: ");
            int Eszam = int.Parse(Console.ReadLine());
            Console.Write("Add meg a második számot:");
            int Mszam = int.Parse(Console.ReadLine());
            Console.WriteLine($"{(Eszam/Mszam) }, Maradék: {Eszam%Mszam}");
            

            Console.ReadKey();
        }
    }
}
