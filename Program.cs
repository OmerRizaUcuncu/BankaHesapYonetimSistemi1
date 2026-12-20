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
            Console.WriteLine("=== 1 - 10. GÜN TOPLU SİSTEM TESTİ ===");
            Console.WriteLine();

            Banka banka = new Banka();

            // --- 1) [2-3. Gün] Müşteri Doğrulama ve Otomatik ID ---
            Console.WriteLine("--- [2-3. Gün] Müşteri Doğrulama Testleri ---");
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
            Console.WriteLine("Müşteri 1 (Id 1 olmalı): " + musteri1);
            Console.WriteLine("Müşteri 2 (Id 2 olmalı): " + musteri2);
            Console.WriteLine("HesapDurumu enum: " + HesapDurumu.Aktif + " / " + HesapDurumu.Kapali);
            Console.WriteLine();

            // --- 2) [8. Gün] Banka Müşteri Ekleme ---
            Console.WriteLine("--- [8. Gün] Banka Müşteri Ekleme Testleri ---");
            banka.MusteriEkle(musteri1);
            banka.MusteriEkle(musteri2);
            Console.WriteLine("Bankadaki müşteri sayısı (2 olmalı): " + banka.Musteriler.Count);

            try
            {
                banka.MusteriEkle(new Musteri("Başka Biri", "12345678901"));
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Mükerrer TC engellendi -> " + ex.Message);
            }
            Console.WriteLine();

            // --- 3) [4-8. Gün] Alt Sınıflar, HesapAc ve 3 Hesap Sınırı ---
            Console.WriteLine("--- [4-8. Gün] Hesap Açma ve 3 Hesap Sınırı ---");
            VadesizHesap vadesiz = new VadesizHesap("TR0001", musteri1, 1000m, 500m);
            BirikimHesabi birikim = new BirikimHesabi("TR0002", musteri1, 24m, 1000m);
            OgrenciHesabi ogrenci = new OgrenciHesabi("TR0003", musteri1, "KMÜ", 3000m);
            VadesizHesap ayseHesap = new VadesizHesap("TR0004", musteri2, 500m, 2000m);

            banka.HesapAc(vadesiz);
            banka.HesapAc(birikim);
            banka.HesapAc(ogrenci);
            banka.HesapAc(ayseHesap);
            Console.WriteLine($"Toplam hesap (4 olmalı): {banka.Hesaplar.Count} | Ahmet: {musteri1.Hesaplar.Count} | Ayşe: {musteri2.Hesaplar.Count}");

            try
            {
                banka.HesapAc(new VadesizHesap("TR0005", musteri1, 500m, 0m));
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("4. hesap engellendi -> " + ex.Message);
            }

            try
            {
                Musteri kayitsiz = new Musteri("Kayıtsız Kişi", "55566677788");
                banka.HesapAc(new VadesizHesap("TR0006", kayitsiz, 500m, 100m));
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
            Console.WriteLine();

            // --- 4) [4-7. Gün] Tek List<Hesap> Üzerinden Çok Biçimli Listeleme ---
            Console.WriteLine("--- [4-7. Gün] Tüm Hesaplar (List<Hesap>) ---");
            foreach (Hesap h in banka.Hesaplar)
            {
                Console.WriteLine(h);
            }
            Console.WriteLine();

            // --- 5) [9. Gün] Banka.Ara Testi ---
            Console.WriteLine("--- [9. Gün] Banka.Ara Testleri ---");
            Console.WriteLine($"'yılmaz' araması (3 olmalı): {banka.Ara("yılmaz").Count}");
            Console.WriteLine($"'tr0002' araması (1 olmalı): {banka.Ara("tr0002").Count}");
            Console.WriteLine($"'ayşe' araması (1 olmalı): {banka.Ara("ayşe").Count}");
            Console.WriteLine();

            // --- 6) [9. Gün] ParaYatir, ParaCek, FaizEkle ve Limitler ---
            Console.WriteLine("--- [9. Gün] Banka İşlem ve Limit Testleri ---");
            banka.ParaCek(vadesiz.Id, 1200m);
            Console.WriteLine($"Vadesiz 1200 TL çekildi -> Bakiye: {vadesiz.Bakiye:N2} TL | Kalan limit: {vadesiz.CekimLimiti():N2} TL");
            try
            {
                banka.ParaCek(vadesiz.Id, 400m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Vadesiz limit aşımı yakalandı -> " + ex.Message);
            }

            banka.FaizEkle(birikim.Id);
            Console.WriteLine($"Birikim aylık faiz eklendi -> Bakiye: {birikim.Bakiye:N2} TL");
            try
            {
                banka.FaizEkle(vadesiz.Id);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Vadesize faiz engellendi -> " + ex.Message);
            }

            Console.WriteLine($"Öğrenci (3000 TL) çekim limiti: {ogrenci.CekimLimiti():N2} TL");
            try
            {
                banka.ParaCek(ogrenci.Id, 2500m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Öğrenci 2000 TL sınırı yakalandı -> " + ex.Message);
            }
            banka.ParaCek(ogrenci.Id, 1500m);
            Console.WriteLine($"Öğrenci 1500 TL çekti -> Bakiye: {ogrenci.Bakiye:N2} TL | Yeni limit: {ogrenci.CekimLimiti():N2} TL");
            Console.WriteLine();

            // --- 7) [9. Gün] Olmayan Hesap ID Testleri ---
            Console.WriteLine("--- [9. Gün] Olmayan ID Hata Testleri ---");
            try
            {
                banka.ParaYatir(999, 100m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Olmayan ID ParaYatir -> " + ex.Message);
            }

            try
            {
                banka.ParaCek(999, 50m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Olmayan ID ParaCek -> " + ex.Message);
            }

            try
            {
                banka.HesapKapat(999);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Olmayan ID HesapKapat -> " + ex.Message);
            }
            Console.WriteLine();

            // --- 8) [9. Gün] HesapKapat ve Kapalı Hesap Engeli ---
            Console.WriteLine("--- [9. Gün] Banka.HesapKapat Testleri ---");
            try
            {
                banka.HesapKapat(vadesiz.Id);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Bakiyeli hesap kapatma engellendi -> " + ex.Message);
            }

            banka.ParaYatir(vadesiz.Id, 700m);
            banka.HesapKapat(vadesiz.Id);
            Console.WriteLine("Vadesiz sıfırlandı ve kapatıldı -> Durum: " + vadesiz.Durum);

            try
            {
                banka.ParaYatir(vadesiz.Id, 50m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Kapalı hesaba yatırma engellendi -> " + ex.Message);
            }
            Console.WriteLine();

            // --- 9) [10. Gün] Müşteri Bakiye ve Toplam Mevduat Raporu ---
            Console.WriteLine(banka.MusteriBakiyeRaporu());

            Console.WriteLine();
            Console.WriteLine("=== 1 - 10. GÜN TÜM TESTLER TAMAMLANDI ===");
            Console.ReadLine();
        }
    }
}