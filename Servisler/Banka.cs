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

        // Dışarıya yalnızca okunur verilir; doğrudan .Add() veya .Clear() yapılamaz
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

            // Aynı TC Kimlik No ile ikinci kez kayıt yapılmasını engelle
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

            // Müşteri bankaya kayıtlı mı kontrol et
            Musteri musteri = MusteriBul(hesap.Sahip.Id);

            // Ödev kuralı: Bir müşterinin en fazla 3 hesabı olabilir
            if (musteri.Hesaplar.Count >= 3)
            {
                throw new GecersizIslemException("Bir müşterinin en fazla 3 hesabı olabilir.");
            }

            // Aynı hesap numarasının tekrar açılmasını engelle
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

        private Musteri MusteriBul(int musteriId)
        {
            foreach (Musteri m in _musteriler)
            {
                if (m.Id == musteriId)
                {
                    return m;
                }
            }

            throw new GecersizIslemException("Belirtilen ID'ye sahip müşteri bulunamadı.");
        }
    }
}