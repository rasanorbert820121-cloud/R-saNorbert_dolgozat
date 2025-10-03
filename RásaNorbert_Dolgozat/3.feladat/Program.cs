using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg a Neved: ");
            string nev = Console.ReadLine();
            Console.Write("Add meg a korod: ");
            int kor =int.Parse( Console.ReadLine());
            
            if (kor>=18)
            {
                Console.WriteLine("Nagykorú! ");
            }
            else if (kor<=18)
            {
                Console.WriteLine("Kiskorú!");
            }

            Console.ReadKey();
        }
    }
}
