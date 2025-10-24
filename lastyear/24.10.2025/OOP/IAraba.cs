using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OOP_I
{
    internal interface IAraba
    {
      public void Sur();
      public string Renk { get; set; }  
      //C# 6 VEYA 7
      //Özel durum
        public void Islem()
        {
            cwriteLine("Araba İşlemleri...");
        }
    }
}