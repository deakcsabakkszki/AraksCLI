using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AraksCLI
{

    public class Program
    {

        static void Main(string[] args)
        {
            List<Arak> arLista = new List<Arak>();
            foreach (string ar in File.ReadAllLines("Arak2024.txt").Skip(1))
            {
                arLista.Add(new Arak(ar));
            }

            Console.WriteLine("1. feladat:");
            Console.WriteLine($"Az állományban {arLista.Count}db termék található.");

            Console.Write("3. feladat: \nKérem adja meg egy termék kódját! ");
            string bekertAdat = Console.ReadLine();
            bool talalt = false;
            foreach (var item in arLista)
            {
                if (item.Kod == bekertAdat)
                {
                    talalt = true;
                    Console.WriteLine($"Termék neve: {item.Megnevezes}, átlagára 2024-ben: {((item.Januar + item.December) / 2.0):F1} Ft");
                }
            }
            if (talalt == false)
            {
                Console.WriteLine("Nincs ilyen termék a listában :(");
            }

        }
    }
}
