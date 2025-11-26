using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Projekt_ALM
{
    class Zaznam
    {

        public DateTime datum { get; set; }
        public string text { get; set; }
        public Zaznam(DateTime datum, string text)
        {
            this.datum = datum;
            this.text = text;
        }
        

    }
}
