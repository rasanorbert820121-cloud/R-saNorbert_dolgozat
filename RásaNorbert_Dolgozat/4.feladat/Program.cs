using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>();
            Random rnd = new Random();
            for (int i = 0; i < 20; i++)
                
            {
                int vszam = rnd.Next(1,101);
                szamok.Add(vszam);


                
            }
            Console.WriteLine($"Lista: {string.Join("", szamok)} ");

            int szamlalo = 0;
            for (int i = 0; i < 20; i++)
            {
                if (i%2==0)
                {
                    szamlalo++;
                }
            }
            Console.WriteLine($"Ennyi páros szám van: {szamlalo}");


            for (int i = 0; i < 20; i++)
            {
                if (i%2!=0)
                {
                    szamlalo++;
                }
            }
            Console.WriteLine($"Ennyi pártalan van: {szamlalo}");



            Console.ReadKey();
        }
    }
}
