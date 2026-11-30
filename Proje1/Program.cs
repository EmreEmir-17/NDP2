using System;

namespace Proje1
{
    public class Program
    {
        static void Main(string[] args)
        {
            DiziListe liste = new DiziListe();

            liste.SonaEkle("Elma");
            liste.SonaEkle("Armut");
            liste.SonaEkle("Çilek");
            liste.ArayaEkle(1, "Muz");

            Console.WriteLine("Eleman Sayısı: " + liste.ElemanSayisi);
            Console.WriteLine("1. İndeksteki Eleman: " + liste[1]);
            Console.WriteLine("Muz var mı?: " + liste.VarMi("Muz"));
            Console.WriteLine("Çilek indeksi: " + liste.Bul("Çilek"));

            liste.Sirala();
            Console.WriteLine("\n--- Sıralı Hali ---");
            foreach (var item in liste)
                Console.WriteLine(item);

            liste.TerCevir();
            Console.WriteLine("\n--- Ters Çevrilmiş Hali ---");
            foreach (var item in liste)
                Console.WriteLine(item);

            liste.Sil("Armut");
            liste.Sil(0);

            Console.WriteLine("\n--- Silme Sonrası ---");
            foreach (var item in liste)
                Console.WriteLine(item);

            liste.Temizle();
            Console.WriteLine("\nTemizle sonrası eleman sayısı: " + liste.ElemanSayisi);
            Console.ReadLine();
        }
    }
}