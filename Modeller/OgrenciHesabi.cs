using BankaHesapYonetimSistemi.Hatalar;

namespace BankaHesapYonetimSistemi.Modeller
{
    public class OgrenciHesabi : Hesap
    {
        private string _okul = "";

        public string Okul
        {
            get { return _okul; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Okul adı boş olamaz.");
                }

                _okul = value.Trim();
            }
        }

        public OgrenciHesabi(string hesapNo, Musteri sahip, string okul, decimal baslangicBakiye = 0)
            : base(hesapNo, sahip, baslangicBakiye)
        {
            Okul = okul;
        }

        public override decimal CekimLimiti()
        {
            if (Bakiye < 2000m)
            {
                return Bakiye;
            }

            return 2000m;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Okul: {_okul} | Çekim Limiti: {CekimLimiti():N2} TL";
        }
    }
}