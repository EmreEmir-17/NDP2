using System;
using System.Collections;

namespace Proje1
{
    public class DiziListe : IEnumerable
    {
        private object[] _dizi;
        private int _elemanSayisi;

        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        // <Kurucu>
        public DiziListe()
        {
            _dizi = new object[4];
            _elemanSayisi = 0;
        }

        private void KapasiteKontrol()
        {
            if (_elemanSayisi == _dizi.Length)
            {
                object[] yeniDizi = new object[_dizi.Length * 2];
                for (int i = 0; i < _elemanSayisi; i++)
                {
                    yeniDizi[i] = _dizi[i];
                }
                _dizi = yeniDizi;
            }
        }

        public void SonaEkle(object eleman)
        {
            KapasiteKontrol();
            _dizi[_elemanSayisi] = eleman;
            _elemanSayisi++;
        }

        public void ArayaEkle(int indeks, object eleman)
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

        // Sil (Overload 1: Değere göre siler - Remove yerine)
        public bool Sil(object eleman)
        {
            int indeks = Bul(eleman);
            if (indeks != -1)
            {
                SilAt(indeks);
                return true;
            }
            return false;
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
                _dizi[i] = _dizi[i + 1];
            }
            _dizi[_elemanSayisi - 1] = null;
            _elemanSayisi--;
        }

        public bool VarMi(object eleman)
        {
            return Bul(eleman) != -1;
        }

        public int Bul(object eleman)
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                if (Equals(_dizi[i], eleman))
                    return i;
            }
            return -1;
        }

        public void Temizle()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                _dizi[i] = null;
            }
            _elemanSayisi = 0;
        }

        // Kabarcık Sıralama (Bubble Sort)
        public void Sirala()
        {
            for (int i = 0; i < _elemanSayisi - 1; i++)
            {
                for (int j = 0; j < _elemanSayisi - i - 1; j++)
                {
                    IComparable mevcut = _dizi[j] as IComparable;
                    if (mevcut != null && mevcut.CompareTo(_dizi[j + 1]) > 0)
                    {
                        object gecici = _dizi[j];
                        _dizi[j] = _dizi[j + 1];
                        _dizi[j + 1] = gecici;
                    }
                }
            }
        }

        public void TerCevir()
        {
            int sol = 0;
            int sag = _elemanSayisi - 1;
            while (sol < sag)
            {
                object gecici = _dizi[sol];
                _dizi[sol] = _dizi[sag];
                _dizi[sag] = gecici;
                sol++;
                sag--;
            }
        }

        // <Endeksleyici>
        public object this[int indeks]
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
        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                yield return _dizi[i];
            }
        }
    }
}