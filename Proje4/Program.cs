using System;
using System.Collections;

namespace Proje4
{
    public class Program
    {
        static void Main(string[] args)
        {
            HashTablo tablo = new HashTablo();

            tablo.Ekle("06", "Ankara");
            tablo.Ekle("34", "İstanbul");
            tablo.Ekle("76", "Iğdır");
            tablo.Ekle("27", "Gaziantep");

            Console.WriteLine("Eleman Sayısı: " + tablo.ElemanSayisi);
            Console.WriteLine("76 için üretilen Hash (Kova İndeksi): " + tablo.HashUret("76"));

            Console.WriteLine("\n--- HashTablo Elemanları (foreach) ---");
            foreach (DictionaryEntry item in tablo)
                Console.WriteLine($"{item.Key} -> {item.Value}");

            Console.WriteLine("\n--- Anahtarlar ---");
            foreach (var k in tablo.Anahtarlar)
                Console.Write(k + " ");

            Console.WriteLine("\n\n--- Değerler ---");
            foreach (var v in tablo.Degerler)
                Console.Write(v + " ");

            tablo.Sil("34");
            Console.WriteLine("\n\n34 silindikten sonra eleman sayısı: " + tablo.ElemanSayisi);

            tablo.Temizle();
            Console.WriteLine("Temizle sonrası eleman sayısı: " + tablo.ElemanSayisi);
            Console.ReadLine();
        }
    }
}