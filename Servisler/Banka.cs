using System;
using System.Collections.Generic;
using BankaHesapYonetimSistemi.Hatalar;
using BankaHesapYonetimSistemi.Modeller;

namespace BankaHesapYonetimSistemi.Servisler
{
    public class Banka
    {
        private List<Musteri> _musteriler = new List<Musteri>();
        private List<Hesap> _hesaplar = new List<Hesap>();

        public IReadOnlyList<Musteri> Musteriler
        {
            get { return _musteriler.AsReadOnly(); }
        }

        public IReadOnlyList<Hesap> Hesaplar
        {
            get { return _hesaplar.AsReadOnly(); }
        }

        public void MusteriEkle(Musteri musteri)
        {
            if (musteri == null)
            {
                throw new GecersizIslemException("Eklenecek müşteri boş olamaz.");
            }

            foreach (Musteri mevcut in _musteriler)
            {
                if (mevcut.TcKimlikNo == musteri.TcKimlikNo)
                {
                    throw new GecersizIslemException("Bu TC Kimlik Numarası ile kayıtlı bir müşteri zaten var.");
                }
            }

            _musteriler.Add(musteri);
        }

        public void HesapAc(Hesap hesap)
        {
            if (hesap == null)
            {
                throw new GecersizIslemException("Açılacak hesap boş olamaz.");
            }

            Musteri musteri = MusteriBul(hesap.Sahip.Id);

            // Ödev kuralı: Bir müşterinin en fazla 3 hesabı olabilir
            if (musteri.Hesaplar.Count >= 3)
            {
                throw new GecersizIslemException("Bir müşterinin en fazla 3 hesabı olabilir.");
            }

            foreach (Hesap mevcut in _hesaplar)
            {
                if (string.Equals(mevcut.HesapNo, hesap.HesapNo, StringComparison.CurrentCultureIgnoreCase))
                {
                    throw new GecersizIslemException("Bu hesap numarası zaten kullanılıyor.");
                }
            }

            _hesaplar.Add(hesap);
            musteri.HesapEkle(hesap);
        }

        public List<Hesap> Ara(string metin)
        {
            List<Hesap> bulunanlar = new List<Hesap>();

            if (string.IsNullOrWhiteSpace(metin))
            {
                return bulunanlar;
            }

            foreach (Hesap hesap in _hesaplar)
            {
                if (hesap.Eslesir(metin))
                {
                    bulunanlar.Add(hesap);
                }
            }

            return bulunanlar;
        }

        public void ParaYatir(int hesapId, decimal tutar)
        {
            Hesap hesap = HesapBul(hesapId);
            hesap.ParaYatir(tutar);
        }

        public void ParaCek(int hesapId, decimal tutar)
        {
            Hesap hesap = HesapBul(hesapId);
            hesap.ParaCek(tutar);
        }

        public void HesapKapat(int hesapId)
        {
            Hesap hesap = HesapBul(hesapId);
            hesap.Kapat();
        }

        public void FaizEkle(int hesapId)
        {
            Hesap hesap = HesapBul(hesapId);

            BirikimHesabi birikimHesabi = hesap as BirikimHesabi;
            if (birikimHesabi == null)
            {
                throw new GecersizIslemException("Faiz yalnızca BirikimHesabi türündeki hesaplara eklenebilir.");
            }

            birikimHesabi.FaizEkle();
        }

        // 10. GÜN: Müşteri bazlı toplam bakiye ve bankanın toplam mevduat raporu
        public string MusteriBakiyeRaporu()
        {
            if (_musteriler.Count == 0)
            {
                return "Bankada kayıtlı müşteri bulunmamaktadır.";
            }

            string rapor = "=== MÜŞTERİ BAKİYE RAPORU ===\n";
            decimal toplamMevduat = 0;

            foreach (Musteri musteri in _musteriler)
            {
                decimal musteriToplamBakiye = 0;

                foreach (Hesap hesap in musteri.Hesaplar)
                {
                    musteriToplamBakiye += hesap.Bakiye;
                }

                toplamMevduat += musteriToplamBakiye;

                rapor += $"[Müşteri #{musteri.Id}] {musteri.AdSoyad} | Hesap Sayısı: {musteri.Hesaplar.Count} | Toplam Bakiye: {musteriToplamBakiye:N2} TL\n";
            }

            rapor += "-----------------------------------\n";
            rapor += $"Bankanın Toplam Mevduatı: {toplamMevduat:N2} TL";

            return rapor;
        }

        private Musteri MusteriBul(int musteriId)
        {
            foreach (Musteri m in _musteriler)
            {
                if (m.Id == musteriId)
                {
                    return m;
                }
            }

            throw new GecersizIslemException("Belirtilen ID (" + musteriId + ") ile kayıtlı müşteri bulunamadı.");
        }

        private Hesap HesapBul(int hesapId)
        {
            foreach (Hesap h in _hesaplar)
            {
                if (h.Id == hesapId)
                {
                    return h;
                }
            }

            throw new GecersizIslemException("Belirtilen ID (" + hesapId + ") ile kayıtlı hesap bulunamadı.");
        }
    }
}