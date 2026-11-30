using System;

namespace Proje6
{
    public class Program
    {
        static void Main(string[] args)
        {
            Liste<string> diller = new Liste<string>();

            diller.Ekle("C#");
            diller.Ekle("Python");
            diller.Ekle("Java");
            diller.Ekle(1, "C++"); // Araya ekleme (Overload)

            Console.WriteLine("Eleman Sayısı: " + diller.ElemanSayisi);
            Console.WriteLine("1. İndeks (Endeksleyici): " + diller[1]);
            Console.WriteLine("Java var mı?: " + diller.VarMi("Java"));
            Console.WriteLine("Python indeksi: " + diller.Bul("Python"));

            diller.Sirala();
            Console.WriteLine("\n--- Sıralı Hali ---");
            foreach (string dil in diller)
                Console.WriteLine(dil);

            diller.TerCevir();
            Console.WriteLine("\n--- Ters Çevrilmiş Hali ---");
            foreach (string dil in diller)
                Console.WriteLine(dil);

            diller.Sil("Java"); // Değere göre sil
            diller.Sil(0);      // İndekse göre sil

            Console.WriteLine("\n--- Silme Sonrası ---");
            foreach (string dil in diller)
                Console.WriteLine(dil);

            diller.Temizle();
            Console.WriteLine("\nTemizle sonrası eleman sayısı: " + diller.ElemanSayisi);
            Console.ReadLine();
        }
    }
}