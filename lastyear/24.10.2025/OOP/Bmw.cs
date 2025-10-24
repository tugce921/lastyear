using System;using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OOP_I
{
    internal class Bmw : IAraba
    {
        public string Renk { get; set; }

        public void Sur()
        {
            Console.WriteLine("BMW sür...");
        }
    }
}