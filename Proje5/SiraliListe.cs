using System;
using System.Collections;

namespace Proje5
{
    public class SiraliListe : IEnumerable
    {
        private object[] _anahtarlar;
        private object[] _degerler;
        private int _elemanSayisi;

        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        public ICollection Anahtarlar
        {
            get
            {
                object[] sonuc = new object[_elemanSayisi];
                for (int i = 0; i < _elemanSayisi; i++)
                    sonuc[i] = _anahtarlar[i];
                return sonuc;
            }
        }

        public ICollection Degerler
        {
            get
            {
                object[] sonuc = new object[_elemanSayisi];
                for (int i = 0; i < _elemanSayisi; i++)
                    sonuc[i] = _degerler[i];
                return sonuc;
            }
        }

        public SiraliListe()
        {
            _anahtarlar = new object[4];
            _degerler = new object[4];
            _elemanSayisi = 0;
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException("Anahtar null olamaz.");

            return anahtar.GetHashCode() & 0x7FFFFFFF;
        }

        private void KapasiteKontrol()
        {
            if (_elemanSayisi == _anahtarlar.Length)
            {
                int yeniBoyut = _anahtarlar.Length * 2;
                object[] yeniAnahtarlar = new object[yeniBoyut];
                object[] yeniDegerler = new object[yeniBoyut];

                for (int i = 0; i < _elemanSayisi; i++)
                {
                    yeniAnahtarlar[i] = _anahtarlar[i];
                    yeniDegerler[i] = _degerler[i];
                }
                _anahtarlar = yeniAnahtarlar;
                _degerler = yeniDegerler;
            }
        }

        public void Ekle(object anahtar, object deger)
        {
            if (anahtar == null)
                throw new ArgumentNullException("Anahtar null olamaz.");

            IComparable karsilastirilabilir = anahtar as IComparable;
            if (karsilastirilabilir == null)
                throw new ArgumentException("Anahtar IComparable arayüzünü uygulamalıdır.");

            int eklenecekIndeks = 0;
            while (eklenecekIndeks < _elemanSayisi)
            {
                int sonuc = karsilastirilabilir.CompareTo(_anahtarlar[eklenecekIndeks]);
                if (sonuc == 0)
                    throw new ArgumentException("Aynı anahtar zaten mevcut.");
                if (sonuc < 0)
                    break;
                eklenecekIndeks++;
            }

            KapasiteKontrol();

            for (int i = _elemanSayisi; i > eklenecekIndeks; i--)
            {
                _anahtarlar[i] = _anahtarlar[i - 1];
                _degerler[i] = _degerler[i - 1];
            }

            _anahtarlar[eklenecekIndeks] = anahtar;
            _degerler[eklenecekIndeks] = deger;
            _elemanSayisi++;
        }

        // Sil (Overload 1: Anahtara göre siler - Remove yerine)
        public void Sil(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException("Anahtar null olamaz.");

            for (int i = 0; i < _elemanSayisi; i++)
            {
                if (Equals(_anahtarlar[i], anahtar))
                {
                    SilAt(i);
                    return;
                }
            }
        }

        // Sil (Overload 2: İndekse göre siler - RemoveAt yerine)
        public void Sil(int indeks)
        {
            SilAt(indeks);
        }

        private void SilAt(int indeks)
        {
            if (indeks < 0 || indeks >= _elemanSayisi)
                throw new IndexOutOfRangeException("Geçersiz indeks.");

            for (int i = indeks; i < _elemanSayisi - 1; i++)
            {
                _anahtarlar[i] = _anahtarlar[i + 1];
                _degerler[i] = _degerler[i + 1];
            }
            _anahtarlar[_elemanSayisi - 1] = null;
            _degerler[_elemanSayisi - 1] = null;
            _elemanSayisi--;
        }

        public void Temizle()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                _anahtarlar[i] = null;
                _degerler[i] = null;
            }
            _elemanSayisi = 0;
        }

        // <Nümeratör>
        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                yield return new DictionaryEntry(_anahtarlar[i], _degerler[i]);
            }
        }
    }
}