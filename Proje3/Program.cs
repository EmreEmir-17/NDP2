using System;

namespace Proje3
{
    public class Program
    {
        static void Main(string[] args)
        {
            Yigin yigin = new Yigin();

            yigin.Doldur("Kitap 1");
            yigin.Doldur("Kitap 2");
            yigin.Doldur("Kitap 3");
            yigin.Doldur("Kitap 4");

            Console.WriteLine("Eleman Sayısı: " + yigin.ElemanSayisi);
            Console.WriteLine("En Üstteki (Bak): " + yigin.Bak());

            Console.WriteLine("\n--- Yığındakiler (foreach - üstten alta) ---");
            foreach (var item in yigin)
                Console.WriteLine(item);

            Console.WriteLine("\nYığından Çekilen (Cek): " + yigin.Cek());
            Console.WriteLine("Yeni En Üstteki (Bak): " + yigin.Bak());

            object[] dizi = yigin.Diziye();
            Console.WriteLine("Diziye çevrilen ilk eleman: " + dizi[0]);

            yigin.Temizle();
            Console.WriteLine("Temizle sonrası eleman sayısı: " + yigin.ElemanSayisi);
            Console.ReadLine();
        }
    }
}