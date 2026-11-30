using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_30
{
    internal class Konyv
    {
        public string Szerzo {  get; set; }
        public string Cim { get; set; }
        public int Oldalszam {  get; set; }

        public Konyv(string cim)
        {
            Cim = cim;
        }

        public Konyv(string szerzo, string cim, int oldalszam)
        {
            Szerzo = szerzo;
            Cim = cim;
            Oldalszam = oldalszam;
        }
    }
}
