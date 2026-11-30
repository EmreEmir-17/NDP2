using System;
using System.Collections;

namespace Proje2
{
    public class Kuyruk : IEnumerable
    {
        private object[] _dizi;
        private int _bas;
        private int _son;
        private int _elemanSayisi;

        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        public Kuyruk()
        {
            _dizi = new object[4];
            _bas = 0;
            _son = 0;
            _elemanSayisi = 0;
        }

        private void KapasiteArtir()
        {
            object[] yeniDizi = new object[_dizi.Length * 2];
            for (int i = 0; i < _elemanSayisi; i++)
            {
                yeniDizi[i] = _dizi[(_bas + i) % _dizi.Length];
            }
            _dizi = yeniDizi;
            _bas = 0;
            _son = _elemanSayisi;
        }

        public void KuyrugaGir(object eleman)
        {
            if (_elemanSayisi == _dizi.Length)
                KapasiteArtir();

            _dizi[_son] = eleman;
            _son = (_son + 1) % _dizi.Length;
            _elemanSayisi++;
        }

        public object KuyruktanCik()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Kuyruk boş.");

            object cikan = _dizi[_bas];
            _dizi[_bas] = null;
            _bas = (_bas + 1) % _dizi.Length;
            _elemanSayisi--;
            return cikan;
        }

        public object Bak()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Kuyruk boş.");

            return _dizi[_bas];
        }

        public void Temizle()
        {
            _dizi = new object[4];
            _bas = 0;
            _son = 0;
            _elemanSayisi = 0;
        }

        public object[] Diziye()
        {
            object[] sonuc = new object[_elemanSayisi];
            for (int i = 0; i < _elemanSayisi; i++)
            {
                sonuc[i] = _dizi[(_bas + i) % _dizi.Length];
            }
            return sonuc;
        }

        // <Nümeratör>
        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                yield return _dizi[(_bas + i) % _dizi.Length];
            }
        }
    }
}