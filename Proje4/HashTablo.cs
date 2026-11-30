using System;
using System.Collections;

namespace Proje4
{
    public class HashTablo : IEnumerable
    {
        private class Dugum
        {
            public object Anahtar;
            public object Deger;
            public Dugum Sonraki;

            public Dugum(object anahtar, object deger)
            {
                Anahtar = anahtar;
                Deger = deger;
                Sonraki = null;
            }
        }

        private Dugum[] _kovalar;
        private int _elemanSayisi;

        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        public ICollection Anahtarlar
        {
            get
            {
                object[] liste = new object[_elemanSayisi];
                int sayac = 0;
                for (int i = 0; i < _kovalar.Length; i++)
                {
                    Dugum mevcut = _kovalar[i];
                    while (mevcut != null)
                    {
                        liste[sayac++] = mevcut.Anahtar;
                        mevcut = mevcut.Sonraki;
                    }
                }
                return liste;
            }
        }

        public ICollection Degerler
        {
            get
            {
                object[] liste = new object[_elemanSayisi];
                int sayac = 0;
                for (int i = 0; i < _kovalar.Length; i++)
                {
                    Dugum mevcut = _kovalar[i];
                    while (mevcut != null)
                    {
                        liste[sayac++] = mevcut.Deger;
                        mevcut = mevcut.Sonraki;
                    }
                }
                return liste;
            }
        }

        public HashTablo()
        {
            _kovalar = new Dugum[16];
            _elemanSayisi = 0;
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException("Anahtar null olamaz.");

            int hashKodu = anahtar.GetHashCode() & 0x7FFFFFFF;
            return hashKodu % _kovalar.Length;
        }

        public void Ekle(object anahtar, object deger)
        {
            if (anahtar == null)
                throw new ArgumentNullException("Anahtar null olamaz.");

            int indeks = HashUret(anahtar);
            Dugum mevcut = _kovalar[indeks];

            while (mevcut != null)
            {
                if (Equals(mevcut.Anahtar, anahtar))
                    throw new ArgumentException("Aynı anahtar zaten mevcut.");
                mevcut = mevcut.Sonraki;
            }

            Dugum yeniDugum = new Dugum(anahtar, deger);
            yeniDugum.Sonraki = _kovalar[indeks];
            _kovalar[indeks] = yeniDugum;
            _elemanSayisi++;
        }

        public void Sil(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException("Anahtar null olamaz.");

            int indeks = HashUret(anahtar);
            Dugum mevcut = _kovalar[indeks];
            Dugum onceki = null;

            while (mevcut != null)
            {
                if (Equals(mevcut.Anahtar, anahtar))
                {
                    if (onceki == null)
                        _kovalar[indeks] = mevcut.Sonraki;
                    else
                        onceki.Sonraki = mevcut.Sonraki;

                    _elemanSayisi--;
                    return;
                }
                onceki = mevcut;
                mevcut = mevcut.Sonraki;
            }
        }

        public void Temizle()
        {
            _kovalar = new Dugum[16];
            _elemanSayisi = 0;
        }

        // <Nümeratör>
        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < _kovalar.Length; i++)
            {
                Dugum mevcut = _kovalar[i];
                while (mevcut != null)
                {
                    yield return new DictionaryEntry(mevcut.Anahtar, mevcut.Deger);
                    mevcut = mevcut.Sonraki;
                }
            }
        }
    }
}