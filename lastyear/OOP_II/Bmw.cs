using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OOP_II
{
    internal class Bmw : Araba
    {
        protected int hiddenData;
        public string Plaka { get; set; }
        public string Model { get; set; }
        public void Sur()
    
        {
           Console.WriteLine("BMW sürülüyor.");
        }
    }
}   