using System;

namespace Proje2
{
    public class Program
    {
        static void Main(string[] args)
        {
            Kuyruk kuyruk = new Kuyruk();

            kuyruk.KuyrugaGir("Müşteri 1");
            kuyruk.KuyrugaGir("Müşteri 2");
            kuyruk.KuyrugaGir("Müşteri 3");
            kuyruk.KuyrugaGir("Müşteri 4");

            Console.WriteLine("Eleman Sayısı: " + kuyruk.ElemanSayisi);
            Console.WriteLine("Sıradaki (Bak): " + kuyruk.Bak());

            Console.WriteLine("\n--- Kuyruktakiler (foreach) ---");
            foreach (var item in kuyruk)
                Console.WriteLine(item);

            Console.WriteLine("\nKuyruktan Çıkan: " + kuyruk.KuyruktanCik());
            Console.WriteLine("Yeni Sıradaki (Bak): " + kuyruk.Bak());

            object[] dizi = kuyruk.Diziye();
            Console.WriteLine("Diziye çevrilen eleman sayısı: " + dizi.Length);

            kuyruk.Temizle();
            Console.WriteLine("Temizle sonrası eleman sayısı: " + kuyruk.ElemanSayisi);
            Console.ReadLine();
        }
    }
}