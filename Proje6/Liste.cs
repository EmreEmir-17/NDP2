using System;
using System.Collections;
using System.Collections.Generic;

namespace Proje6
{
    public class Liste<T> : IEnumerable<T>
    {
        private T[] _dizi;
        private int _elemanSayisi;

        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        // <Kurucu>
        public Liste()
        {
            _dizi = new T[4];
            _elemanSayisi = 0;
        }

        public Liste(int baslangicKapasitesi)
        {
            if (baslangicKapasitesi < 0)
                throw new ArgumentOutOfRangeException("Kapasite negatif olamaz.");
            _dizi = new T[baslangicKapasitesi == 0 ? 4 : baslangicKapasitesi];
            _elemanSayisi = 0;
        }

        private void KapasiteKontrol()
        {
            if (_elemanSayisi == _dizi.Length)
            {
                T[] yeniDizi = new T[_dizi.Length * 2];
                for (int i = 0; i < _elemanSayisi; i++)
                {
                    yeniDizi[i] = _dizi[i];
                }
                _dizi = yeniDizi;
            }
        }

        // Ekle (Overload 1: Add yerine - Sona ekler)
        public void Ekle(T eleman)
        {
            KapasiteKontrol();
            _dizi[_elemanSayisi] = eleman;
            _elemanSayisi++;
        }

        // Ekle (Overload 2: Insert yerine - Araya ekler)
        public void Ekle(int indeks, T eleman)
        {
            if (indeks < 0 || indeks > _elemanSayisi)
                throw new IndexOutOfRangeException("Geçersiz indeks.");

            KapasiteKontrol();
            for (int i = _elemanSayisi; i > indeks; i--)
            {
                _dizi[i] = _dizi[i - 1];
            }
            _dizi[indeks] = eleman;
            _elemanSayisi++;
        }

        // Sil (Overload 1: Remove yerine - Değere göre siler)
        public bool Sil(T eleman)
        {
            int indeks = Bul(eleman);
            if (indeks != -1)
            {
                SilAt(indeks);
                return true;
            }
            return false;
        }

        // Sil (Overload 2: RemoveAt yerine - İndekse göre siler)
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
                _dizi[i] = _dizi[i + 1];
            }
            _dizi[_elemanSayisi - 1] = default(T);
            _elemanSayisi--;
        }

        public bool VarMi(T eleman)
        {
            return Bul(eleman) != -1;
        }

        public int Bul(T eleman)
        {
            EqualityComparer<T> karsilastirici = EqualityComparer<T>.Default;
            for (int i = 0; i < _elemanSayisi; i++)
            {
                if (karsilastirici.Equals(_dizi[i], eleman))
                    return i;
            }
            return -1;
        }

        public void Temizle()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                _dizi[i] = default(T);
            }
            _elemanSayisi = 0;
        }

        // Seçmeli Sıralama (Selection Sort)
        public void Sirala()
        {
            Comparer<T> karsilastirici = Comparer<T>.Default;
            for (int i = 0; i < _elemanSayisi - 1; i++)
            {
                int minIndeks = i;
                for (int j = i + 1; j < _elemanSayisi; j++)
                {
                    if (karsilastirici.Compare(_dizi[j], _dizi[minIndeks]) < 0)
                        minIndeks = j;
                }
                if (minIndeks != i)
                {
                    T gecici = _dizi[i];
                    _dizi[i] = _dizi[minIndeks];
                    _dizi[minIndeks] = gecici;
                }
            }
        }

        public void TerCevir()
        {
            int sol = 0;
            int sag = _elemanSayisi - 1;
            while (sol < sag)
            {
                T gecici = _dizi[sol];
                _dizi[sol] = _dizi[sag];
                _dizi[sag] = gecici;
                sol++;
                sag--;
            }
        }

        // <Endeksleyici>
        public T this[int indeks]
        {
            get
            {
                if (indeks < 0 || indeks >= _elemanSayisi)
                    throw new IndexOutOfRangeException("Geçersiz indeks.");
                return _dizi[indeks];
            }
            set
            {
                if (indeks < 0 || indeks >= _elemanSayisi)
                    throw new IndexOutOfRangeException("Geçersiz indeks.");
                _dizi[indeks] = value;
            }
        }

        // <Nümeratör>
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                yield return _dizi[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}