using System;
using System.Collections;

namespace Proje3
{
    public class Yigin : IEnumerable
    {
        private object[] _dizi;
        private int _elemanSayisi;

        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        public Yigin()
        {
            _dizi = new object[4];
            _elemanSayisi = 0;
        }

        public void Doldur(object eleman)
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

            _dizi[_elemanSayisi] = eleman;
            _elemanSayisi++;
        }

        public object Cek()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Yığın boş.");

            _elemanSayisi--;
            object ustEleman = _dizi[_elemanSayisi];
            _dizi[_elemanSayisi] = null;
            return ustEleman;
        }

        public object Bak()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Yığın boş.");

            return _dizi[_elemanSayisi - 1];
        }

        public void Temizle()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                _dizi[i] = null;
            }
            _elemanSayisi = 0;
        }

        public object[] Diziye()
        {
            object[] sonuc = new object[_elemanSayisi];
            for (int i = 0; i < _elemanSayisi; i++)
            {
                sonuc[i] = _dizi[_elemanSayisi - 1 - i];
            }
            return sonuc;
        }

        // <Nümeratör> (En üstteki elemandan aşağıya doğru okur)
        public IEnumerator GetEnumerator()
        {
            for (int i = _elemanSayisi - 1; i >= 0; i--)
            {
                yield return _dizi[i];
            }
        }
    }
}