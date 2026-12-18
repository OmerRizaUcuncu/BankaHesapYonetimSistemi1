using System;
using System.Collections.Generic;
using BankaHesapYonetimSistemi.Arayuzler;
using BankaHesapYonetimSistemi.Hatalar;
using BankaHesapYonetimSistemi.Modeller;
using BankaHesapYonetimSistemi.Servisler;

namespace BankaHesapYonetimSistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TOPLU SİSTEM TESTİ ===");
            Console.WriteLine();

            Banka banka = new Banka();

            // --- 1) 2-3. GÜN: MUSTERI DOĞRULAMA VE OTOMATİK ID TESTİ ---
            Console.WriteLine("--- [2-3. Gün] Müşteri ve Doğrulama Testleri ---");
            try
            {
                Musteri hataliAd = new Musteri("   ", "11111111111");
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Boş ad yakalandı -> " + ex.Message);
            }

            try
            {
                Musteri eksikTc = new Musteri("Mehmet Kaya", "12345");
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Eksik TC yakalandı -> " + ex.Message);
            }

            try
            {
                Musteri harfliTc = new Musteri("Mehmet Kaya", "1234567890a");
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Harfli TC yakalandı -> " + ex.Message);
            }

            Musteri musteri1 = new Musteri("Ahmet Yılmaz", "12345678901");
            Musteri musteri2 = new Musteri("Ayşe Demir", "98765432109");
            Console.WriteLine("Geçerli müşteri 1 (Id 1 olmalı): " + musteri1);
            Console.WriteLine("Geçerli müşteri 2 (Id 2 olmalı): " + musteri2);
            Console.WriteLine("HesapDurumu enum: " + HesapDurumu.Aktif + " / " + HesapDurumu.Kapali);
            Console.WriteLine();

            // --- 2) 8. GÜN: BANKA SERVİSİ MÜŞTERİ EKLEME ---
            Console.WriteLine("--- [8. Gün] Banka Müşteri Ekleme Testleri ---");
            banka.MusteriEkle(musteri1);
            banka.MusteriEkle(musteri2);
            Console.WriteLine("Bankadaki müşteri sayısı (2 olmalı): " + banka.Musteriler.Count);

            try
            {
                Musteri ayniTc = new Musteri("Başka Biri", "12345678901");
                banka.MusteriEkle(ayniTc);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Mükerrer TC engellendi -> " + ex.Message);
            }
            Console.WriteLine();

            // --- 3) 4-8. GÜN: ALT SINIFLAR VE BANKA.HESAPAC TESTLERİ ---
            Console.WriteLine("--- [4-8. Gün] Hesap Açma ve 3 Hesap Sınırı ---");
            VadesizHesap vadesiz = new VadesizHesap("TR0001", musteri1, 1000m, 500m);
            BirikimHesabi birikim = new BirikimHesabi("TR0002", musteri1, 24m, 1000m);
            OgrenciHesabi ogrenci = new OgrenciHesabi("TR0003", musteri1, "KMÜ", 3000m);

            banka.HesapAc(vadesiz);
            banka.HesapAc(birikim);
            banka.HesapAc(ogrenci);
            Console.WriteLine($"Toplam hesap (3 olmalı): {banka.Hesaplar.Count} | Ahmet'in hesap sayısı: {musteri1.Hesaplar.Count}");

            try
            {
                banka.HesapAc(new VadesizHesap("TR0004", musteri1, 500m, 0m));
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("4. hesap engellendi -> " + ex.Message);
            }

            try
            {
                Musteri kayitsiz = new Musteri("Kayıtsız Kişi", "55566677788");
                banka.HesapAc(new VadesizHesap("TR0005", kayitsiz, 500m, 100m));
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Kayıtsız müşteri hesabı engellendi -> " + ex.Message);
            }

            try
            {
                banka.HesapAc(new VadesizHesap("TR0001", musteri2, 500m, 100m));
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Aynı hesap no engellendi -> " + ex.Message);
            }

            try
            {
                VadesizHesap hataliVadesiz = new VadesizHesap("TR0006", musteri2, -100m, 0m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Negatif ek hesap engellendi -> " + ex.Message);
            }

            try
            {
                BirikimHesabi hataliBirikim = new BirikimHesabi("TR0007", musteri2, -5m, 100m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Negatif faiz engellendi -> " + ex.Message);
            }

            try
            {
                OgrenciHesabi hataliOgrenci = new OgrenciHesabi("TR0008", musteri2, "  ", 100m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Boş okul engellendi -> " + ex.Message);
            }
            Console.WriteLine();

            // --- 4) ÇOK BİÇİMLİLİK (TEK LİSTEDEN LİSTELEME) ---
            Console.WriteLine("--- [4-7. Gün] Tek List<Hesap> Üzerinden Listeleme ---");
            foreach (Hesap h in banka.Hesaplar)
            {
                Console.WriteLine(h);
            }
            Console.WriteLine();

            // --- 5) 5-7. GÜN: PARA YATIRMA, ÇEKME, FAİZ VE LİMİT TESTLERİ ---
            Console.WriteLine("--- [5-7. Gün] İşlem ve Limit Testleri ---");
            vadesiz.ParaCek(1200m);
            Console.WriteLine($"Vadesiz 1200 TL çekildi -> Bakiye: {vadesiz.Bakiye:N2} TL | Kalan limit: {vadesiz.CekimLimiti():N2} TL");
            try
            {
                vadesiz.ParaCek(400m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Vadesiz limit aşımı yakalandı -> " + ex.Message);
            }

            birikim.FaizEkle();
            Console.WriteLine($"Birikim aylık faiz eklendi -> Bakiye: {birikim.Bakiye:N2} TL");
            try
            {
                birikim.ParaCek(1100m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Birikim limit aşımı yakalandı -> " + ex.Message);
            }

            Console.WriteLine($"Öğrenci (3000 TL) çekim limiti: {ogrenci.CekimLimiti():N2} TL");
            try
            {
                ogrenci.ParaCek(2500m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Öğrenci 2000 TL sınırı yakalandı -> " + ex.Message);
            }
            ogrenci.ParaCek(1500m);
            Console.WriteLine($"Öğrenci 1500 TL çekti -> Bakiye: {ogrenci.Bakiye:N2} TL | Yeni limit: {ogrenci.CekimLimiti():N2} TL");
            Console.WriteLine();

            // --- 6) 2-4. GÜN: IAranabilir (ESLESIR) TESTİ ---
            Console.WriteLine("--- [2-4. Gün] IAranabilir Arama Testi ---");
            IAranabilir arananMusteri = musteri1;
            IAranabilir arananHesap = vadesiz;
            Console.WriteLine("Müşteride 'yılmaz' arama: " + arananMusteri.Eslesir("yılmaz"));
            Console.WriteLine("Hesapta 'tr0001' arama: " + arananHesap.Eslesir("tr0001"));
            Console.WriteLine("Hesapta 'ayşe' arama: " + arananHesap.Eslesir("ayşe"));
            Console.WriteLine();

            // --- 7) 4. GÜN: KAPATMA VE KAPALI HESAP ENGELİ ---
            Console.WriteLine("--- [4. Gün] Hesap Kapatma Testleri ---");
            try
            {
                vadesiz.Kapat();
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Eksili hesap kapatma engellendi -> " + ex.Message);
            }

            vadesiz.ParaYatir(700m);
            vadesiz.Kapat();
            Console.WriteLine("Vadesiz sıfırlandı ve kapatıldı -> Durum: " + vadesiz.Durum);

            try
            {
                vadesiz.ParaYatir(50m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Kapalı hesaba yatırma engellendi -> " + ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("===  TÜM TESTLER TAMAMLANDI ===");
            Console.ReadLine();
        }
    }
}