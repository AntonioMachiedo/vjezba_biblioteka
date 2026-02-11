using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace vjezba_biblioteka
{
    internal class knjiga
    {
        public string Naslov { get; set; }
        public string Autor { get; set; }
        public string Godina { get; set; }
        public string Žanr { get; set; }
        public int Stranice { get; set; }
        public bool Dostupna { get; set; }

        public override string ToString()
        {
            return Naslov + "," +Autor + "," +Godina + ","+ Žanr + ","+ Stranice + ","+ Dostupna;
        }
    }
}

