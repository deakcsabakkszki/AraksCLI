using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AraksCLI
{
    public class Arak
    {
        public string Kod { get; private set; }
        public string Megnevezes { get; private set; }
        public int December { get; private set; }
        public int Januar { get; private set; }
        public Arak(string sor)
        {
            string[] egySor = sor.Split('\t');
            Kod = egySor[0];
            Megnevezes = egySor[1].Split(',')[0];
            December = int.Parse(egySor[2]);
            Januar = int.Parse(egySor[3]);
        }
    }
}
