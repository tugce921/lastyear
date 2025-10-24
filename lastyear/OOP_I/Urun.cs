using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OOP_I
{
    internal class Urun
    {
       private int id;
       //özellik
       //1-property'nin kullanacağı değişkeni tanımla
       public int UrunId
         {
              //2-get ve set metotlarını tanımla
              get { return id; }
              set { id = value; }
         }
         //C# 3.0 ile gelen otomatik özellikler
         //İhtiyacı olan değişkeni kendisi oluşturur
         public string UrunAdi { get; set; }
         public Urun(int id)
            {
                
            }
            public Urun()
            {

            }
            //yıkıcı metod
            //bir sınıfta bir tane olabilir
            // performans açısından kullanma
            //IDisposable arayüzü kullan
            ~Urun()
            {

            }
    }
}