using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ciklusok3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> randomszamok = new List<int>();
            Random rnd = new Random();

            for (int i = 0; i < 50; i++)
            {
                randomszamok.Add(rnd.Next(1, 101));
            }

            int osszeg = 0;
            int db = 0;
            foreach (int szam in randomszamok)
            {
                osszeg += szam;
                db++;
            }
            Console.WriteLine($"Összeg: {osszeg}");
            Console.WriteLine($"Átlag: {osszeg / db}");

            int kicsi = randomszamok[0];
            int nagy = randomszamok[0];
            foreach (int szam in randomszamok)
            {
                if (szam < kicsi)
                {
                    kicsi = szam;
                }

                if (szam > nagy)
                {
                    nagy = szam;
                }
            }
            Console.WriteLine($"Legkisebb szám: {kicsi}");
            Console.WriteLine($"Legnagyobb szám: {nagy}");
            bool otnelkisebb = false;
            foreach (int szam in randomszamok)
            {
                if (szam < 5)
                {
                    otnelkisebb = true;
                }
            }
            if (otnelkisebb)
            {
                Console.WriteLine("Van 5-nél kisebb");
            }
            else
            {
                Console.WriteLine("Nincs 5-nél kisebb");
            }

            int kilencvendb = 0;
            List<int> kilencvenek = new List<int>();
            foreach (int szam in randomszamok)
            {
                if (szam > 90)
                {
                    kilencvenek.Add(szam);
                    kilencvendb += 1;
                }
            }
            Console.WriteLine($"90-nél nagyobb számok darabszáma: {kilencvendb}");
            Console.Write($"90-nél nagyobb számok: ");
            foreach (int szam in kilencvenek)
            {
                Console.Write("{0} ", szam.ToString());
            }


        }
    }
}

