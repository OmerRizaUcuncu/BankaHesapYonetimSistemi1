using System;
using BankaHesapYonetimSistemi.Arayuzler;
using BankaHesapYonetimSistemi.Hatalar;

namespace BankaHesapYonetimSistemi.Modeller
{
    public abstract class Hesap : IAranabilir
    {
       
        private static int _sonrakiId = 1;

        private int _id;
        private string _hesapNo = "";
        private Musteri _sahip;
        private decimal _bakiye;
        private HesapDurumu _durum;
        private DateTime _acilisTarihi;

        public int Id
        {
            get { return _id; }
        }

        public string HesapNo
        {
            get { return _hesapNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Hesap numarası boş olamaz.");
                }

                _hesapNo = value.Trim();
            }
        }

        public Musteri Sahip
        {
            get { return _sahip; }
        }

        
        public decimal Bakiye
        {
            get { return _bakiye; }
            private set { _bakiye = value; }
        }

        public HesapDurumu Durum
        {
            get { return _durum; }
            private set { _durum = value; }
        }

        public DateTime AcilisTarihi
        {
            get { return _acilisTarihi; }
        }

        protected Hesap(string hesapNo, Musteri sahip, decimal baslangicBakiye = 0)
        {
            if (sahip == null)
            {
                throw new GecersizIslemException("Hesap sahibi boş olamaz.");
            }

            if (baslangicBakiye < 0)
            {
                throw new GecersizIslemException("Başlangıç bakiyesi negatif olamaz.");
            }

            
            HesapNo = hesapNo;
            _sahip = sahip;
            Bakiye = baslangicBakiye;
            Durum = HesapDurumu.Aktif;
            _acilisTarihi = DateTime.Now;

            _id = _sonrakiId;
            _sonrakiId++;
        }

       
        public abstract decimal CekimLimiti();

        public void ParaYatir(decimal tutar)
        {
            if (Durum == HesapDurumu.Kapali)
            {
                throw new GecersizIslemException("Kapalı hesaba para yatırılamaz.");
            }

            if (tutar <= 0)
            {
                throw new GecersizIslemException("Yatırılacak tutar sıfırdan büyük olmalıdır.");
            }

            Bakiye += tutar;
        }

        public void ParaCek(decimal tutar)
        {
            if (Durum == HesapDurumu.Kapali)
            {
                throw new GecersizIslemException("Kapalı hesaptan para çekilemez.");
            }

            if (tutar <= 0)
            {
                throw new GecersizIslemException("Çekilecek tutar sıfırdan büyük olmalıdır.");
            }

            decimal limit = CekimLimiti();
            if (tutar > limit)
            {
                throw new GecersizIslemException($"Çekim limiti aşıldı. En fazla {limit:N2} TL çekebilirsiniz.");
            }

            Bakiye -= tutar;
        }

        public void Kapat()
        {
            if (Durum == HesapDurumu.Kapali)
            {
                throw new GecersizIslemException("Bu hesap zaten kapalı.");
            }

            if (Bakiye != 0)
            {
                throw new GecersizIslemException("Bakiyesi sıfır olmayan hesap kapatılamaz.");
            }

            Durum = HesapDurumu.Kapali;
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            string aranan = metin.Trim();

            return _hesapNo.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || _sahip.Eslesir(aranan);
        }

        public override string ToString()
        {
            return $"[{GetType().Name} #{_id}] No: {_hesapNo} | Sahip: {_sahip.AdSoyad} | Bakiye: {_bakiye:N2} TL | Durum: {_durum} | Açılış: {_acilisTarihi:dd.MM.yyyy}";
        }
    }
}