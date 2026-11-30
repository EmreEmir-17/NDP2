using System;
using System.Collections;

namespace Proje5
{
    public class Program
    {
        static void Main(string[] args)
        {
            SiraliListe liste = new SiraliListe();

            liste.Ekle("76", "Iğdır");
            liste.Ekle("06", "Ankara");
            liste.Ekle("34", "İstanbul");
            liste.Ekle("27", "Gaziantep");

            Console.WriteLine("Eleman Sayısı: " + liste.ElemanSayisi);
            Console.WriteLine("76 için HashUret: " + liste.HashUret("76"));

            Console.WriteLine("\n--- Anahtara Göre Otomatik Sıralı Liste (foreach) ---");
            foreach (DictionaryEntry item in liste)
                Console.WriteLine($"{item.Key} -> {item.Value}");

            Console.WriteLine("\n--- Anahtarlar ---");
            foreach (var k in liste.Anahtarlar)
                Console.Write(k + " ");

            Console.WriteLine("\n\n--- Değerler ---");
            foreach (var v in liste.Degerler)
                Console.Write(v + " ");

            liste.Sil("34"); // Anahtara göre sil
            liste.Sil(0);    // İndekse göre sil (06 Ankara gider)

            Console.WriteLine("\n\n--- Silme Sonrası ---");
            foreach (DictionaryEntry item in liste)
                Console.WriteLine($"{item.Key} -> {item.Value}");

            liste.Temizle();
            Console.WriteLine("\nTemizle sonrası eleman sayısı: " + liste.ElemanSayisi);
            Console.ReadLine();
        }
    }
}