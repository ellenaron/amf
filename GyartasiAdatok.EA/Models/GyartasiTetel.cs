using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GyartasiAdatok.EA.Models
{
    internal class GyartasiTetel
    {
        public string Rajzszam { get; set; } = string.Empty;
        public string Tetelszam { get; set; } = string.Empty;
        public int Darabszam { get; set; }
        public decimal Koltseg { get; set; }          
        public double GyartasiIdo { get; set; }       
        public string Megnevezes { get; set; } = string.Empty;
    }
}
