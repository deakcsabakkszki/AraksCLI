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


        }
    }
}
