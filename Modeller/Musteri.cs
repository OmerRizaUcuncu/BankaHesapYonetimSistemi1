using System;
using System.Collections.Generic;
using BankaHesapYonetimSistemi.Arayuzler;
using BankaHesapYonetimSistemi.Hatalar;

namespace BankaHesapYonetimSistemi.Modeller
{
    public class Musteri : IAranabilir
    {
        
        private static int _sonrakiId = 1;

        private int _id;
        private string _adSoyad = "";
        private string _tcKimlikNo = "";
        private List<Hesap> _hesaplar = new List<Hesap>();

        public int Id
        {
            get { return _id; }
        }

        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Müşteri adı soyadı boş olamaz.");
                }

                _adSoyad = value.Trim();
            }
        }

        public string TcKimlikNo
        {
            get { return _tcKimlikNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("TC Kimlik No boş olamaz.");
                }

                string temizTc = value.Trim();

                if (temizTc.Length != 11)
                {
                    throw new GecersizIslemException("TC Kimlik No tam olarak 11 haneli olmalıdır.");
                }

                for (int i = 0; i < temizTc.Length; i++)
                {
                    if (temizTc[i] < '0' || temizTc[i] > '9')
                    {
                        throw new GecersizIslemException("TC Kimlik No yalnızca rakamlardan oluşmalıdır.");
                    }
                }

                _tcKimlikNo = temizTc;
            }
        }

        
        public IReadOnlyList<Hesap> Hesaplar
        {
            get { return _hesaplar.AsReadOnly(); }
        }

        public Musteri(string adSoyad, string tcKimlikNo)
        {
           
            AdSoyad = adSoyad;
            TcKimlikNo = tcKimlikNo;

            _id = _sonrakiId;
            _sonrakiId++;
        }

        
        internal void HesapEkle(Hesap hesap)
        {
            if (hesap == null)
            {
                throw new GecersizIslemException("Eklenecek hesap boş olamaz.");
            }

            if (!_hesaplar.Contains(hesap))
            {
                _hesaplar.Add(hesap);
            }
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            string aranan = metin.Trim();

            return _adSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || _tcKimlikNo.Contains(aranan);
        }

        public override string ToString()
        {
            return $"[Müşteri #{_id}] {_adSoyad} (TC: {_tcKimlikNo}) | Hesap Sayısı: {_hesaplar.Count}";
        }
    }
}