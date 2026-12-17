using System;
using BankaHesapYonetimSistemi.Hatalar;

namespace BankaHesapYonetimSistemi.Modeller
{
    public class BirikimHesabi : Hesap
    {
        private decimal _faizOrani;

        public decimal FaizOrani
        {
            get { return _faizOrani; }
            set
            {
                if (value < 0)
                {
                    throw new GecersizIslemException("Faiz oranı negatif olamaz.");
                }

                _faizOrani = value;
            }
        }

        public BirikimHesabi(string hesapNo, Musteri sahip, decimal faizOrani, decimal baslangicBakiye = 0)
            : base(hesapNo, sahip, baslangicBakiye)
        {
            FaizOrani = faizOrani;
        }

        public override decimal CekimLimiti()
        {
            return Bakiye;
        }

        public void FaizEkle()
        {
            if (Durum == HesapDurumu.Kapali)
            {
                throw new GecersizIslemException("Kapalı hesaba faiz eklenemez.");
            }

            if (_faizOrani <= 0)
            {
                throw new GecersizIslemException("Faiz oranı sıfırdan büyük olmalıdır.");
            }

            if (Bakiye <= 0)
            {
                throw new GecersizIslemException("Bakiye sıfır veya negatif olduğu için faiz eklenemez.");
            }

            decimal aylikFaiz = Math.Round(Bakiye * (_faizOrani / 100m) / 12m, 2);
            if (aylikFaiz <= 0)
            {
                throw new GecersizIslemException("Hesaplanan aylık faiz tutarı 0,00 TL olduğu için eklenemedi.");
            }

            // Bakiye'nin set kısmı private olduğu için ParaYatir üzerinden eklenir
            ParaYatir(aylikFaiz);
        }

        public override string ToString()
        {
            return base.ToString() + $" | Yıllık Faiz: %{_faizOrani:N2} | Çekim Limiti: {CekimLimiti():N2} TL";
        }
    }
}