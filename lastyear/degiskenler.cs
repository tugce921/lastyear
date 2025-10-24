using System;

namespace degiskenler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //açıklama satırı
            /*
             Çoklu açıklama satırı
            */
            consoleYazdir();

            // değişken tanımlama ve console'a yazdırma
            Console.WriteLine("\nDeğişken tanımlama ve console'a yazdırma örnekleri:\n");
            int sayı = 12;
            char karakter = 'A';

            Console.WriteLine(sayı);
            Console.WriteLine(karakter);

            //if fonksiyonları
            Console.WriteLine("\nIf Örneği:\n");
            if (sayı > 10)
            {
                Console.WriteLine("Sayı 10'dan büyük.");
            }
            else
            {
                Console.WriteLine("Sayı 10'dan küçük veya eşittir.");
            }

<<<<<<< Updated upstream
            // döngü örneği
            Console.WriteLine("\nDöngü Örnekleri:\n");
=======
            Console.WriteLine("Donguler");
            // döngü örneği
>>>>>>> Stashed changes
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Döngü sayısı: " + i);
            }
<<<<<<< Updated upstream

            /* Sonsuz Döngü Örneği:
            for (;;)
                Console.WriteLine("Bu bir sonsuz döngüdür.");
            */

=======
>>>>>>> Stashed changes
            while (sayı > 0)
            {
                Console.WriteLine("Sayı: " + sayı);
                sayı--;
            }
<<<<<<< Updated upstream

            //diziler
            Console.WriteLine("\nDizi Örneği:");
            int[] sayilar = { 1, 2, 3, 4, 5 };
            int[] numbers = new int[5]; // boş dizi tanımlama
            foreach (int s in sayilar)
            {
                Console.WriteLine("Dizi elemanı: " + s);
            }
            foreach (int s in numbers)
            {
                Console.WriteLine("Boş dizinin elemanı: " + s); // tüm elemanlar 0'dır
            }

            Console.WriteLine("Faktöriyel: " + Faktoriyel(3));
        }

        static void consoleYazdir()
        {
            Console.WriteLine("\nConsole'a yazdırma örneği:\n");
            Console.WriteLine("Hello World!");
        }
        
        static int Faktoriyel(int n)
        {
            if (n <= 1) return 1;
            return n * Faktoriyel(n - 1);
=======
            while (true)
            {
                Console.WriteLine("Sonsuz döngü");
                break; // Sonsuz döngüyü kırmak için break kullanıyoruz
            }
            Console.WriteLine("diziler");   
            // dizi örneği  
            int[] sayilar = { 1, 2, 3, 4, 5 };  
            int[] sayilar2 = new int[5];    
            foreach (int sayi in sayilar2)  
            {  
                Console.WriteLine(sayi);
                
            } 
            /*
        int no;
        Console.writeline(no); //hata verir çünkü no değişkeni tanımlandı ama değer ataması yapılmadı   
        */
        Console.WriteLine("");
        int no=new int(); //değer ataması yapıldı
        Console.WriteLine(no); //0 yazdırır çünkü int türünün varsayılan değeri 0'dır
            //tek bouytlu diziler
            int[] dizi1 = new int[5];
        
        //iki boyutlu diziler
        int[,] dizi2 = new int[3, 4];
        //üç boyutlu diziler
        int[,,] dizi3 = new int[2, 3, 4];
         Console.WriteLine("");
        Console.WriteLine("Metodlar");
        Yaz();
        Console.WriteLine(Topla(3, 5));
        }
        static void Yaz()
        {
            Console.WriteLine("Merhaba");

        }
        static int Topla(int a, int b)
        {
            return a + b;
>>>>>>> Stashed changes
        }
    }
}