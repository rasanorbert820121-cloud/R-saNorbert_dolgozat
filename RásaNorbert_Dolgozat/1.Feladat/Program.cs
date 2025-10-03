using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.Feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Egy kg alma ára: ");
            int alma = int.Parse(Console.ReadLine());
            Console.Write("hány kg almát veszel:");
            int almadb = int.Parse(Console.ReadLine());
            int darab = alma * almadb;
            Console.Write($"Ennyi az alma ár:  {darab}");

            Console.ReadKey();
        }
    }
}
