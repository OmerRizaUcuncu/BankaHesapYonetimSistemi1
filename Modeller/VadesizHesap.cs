using BankaHesapYonetimSistemi.Hatalar;

namespace BankaHesapYonetimSistemi.Modeller
{
    public class VadesizHesap : Hesap
    {
        private decimal _ekHesapLimiti;

        public decimal EkHesapLimiti
        {
            get { return _ekHesapLimiti; }
            set
            {
                if (value < 0)
                {
                    throw new GecersizIslemException("Ek hesap limiti negatif olamaz.");
                }

                _ekHesapLimiti = value;
            }
        }

        public VadesizHesap(string hesapNo, Musteri sahip, decimal ekHesapLimiti, decimal baslangicBakiye = 0)
            : base(hesapNo, sahip, baslangicBakiye)
        {
            EkHesapLimiti = ekHesapLimiti;
        }

        public override decimal CekimLimiti()
        {
            return Bakiye + _ekHesapLimiti;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Ek Hesap Limiti: {_ekHesapLimiti:N2} TL | Çekim Limiti: {CekimLimiti():N2} TL";
        }
    }
}