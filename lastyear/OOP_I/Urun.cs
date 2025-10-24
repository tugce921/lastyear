using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
<<<<<<< Updated upstream

=======
>>>>>>> Stashed changes
namespace OOP_I
{
    internal class Urun
    {
<<<<<<< Updated upstream
        private int id;

        //özellikl
        //1- property'nin kullanacağı değikeni tanımla...
        public int UrunID
        {
            get { return id; }
            set { id = value; }
        }

        //C# 3.0
        //ihtiyacı olan değişkeni kendisi tanımlar...
        public string UrunAdi { get; set; }

        public Urun(int id)
        {

        }

        public Urun()
        {

        }
        
        //Yıkıcı metod
        //bir sınıfta bir tane olabilir
        //performans açısından kullanma
        //IDisposable arayüzü kullan
        ~Urun()
        {

        }

=======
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
>>>>>>> Stashed changes
    }
}