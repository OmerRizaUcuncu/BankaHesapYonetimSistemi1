using System;
using System.Collections.Generic;
using BankaHesapYonetimSistemi.Arayuzler;
using BankaHesapYonetimSistemi.Hatalar;
using BankaHesapYonetimSistemi.Modeller;

namespace BankaHesapYonetimSistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===  Banka Hesap Yönetim Sistemi Testi ===");
            Console.WriteLine();

            // 1) Müşteriler ve 3 farklı hesap türü
            Musteri musteri1 = new Musteri("Ahmet Yılmaz", "12345678901");
            Musteri musteri2 = new Musteri("Ayşe Demir", "98765432109");

            VadesizHesap vadesiz = new VadesizHesap("TR0001", musteri1, 1000m, 500m);
            BirikimHesabi birikim = new BirikimHesabi("TR0002", musteri1, 24m, 1000m);
            OgrenciHesabi ogrenci = new OgrenciHesabi("TR0003", musteri2, "KMÜ", 3000m);

            musteri1.HesapEkle(vadesiz);
            musteri1.HesapEkle(birikim);
            musteri2.HesapEkle(ogrenci);

            // 2) Tek bir List<Hesap> üzerinden çok biçimli listeleme
            List<Hesap> tumHesaplar = new List<Hesap> { vadesiz, birikim, ogrenci };
            Console.WriteLine("--- Tüm Hesaplar ---");
            foreach (Hesap h in tumHesaplar)
            {
                Console.WriteLine(h);
            }
            Console.WriteLine();

            // 3) VadesizHesap eksiye düşme ve limit testi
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

            // 4) BirikimHesabi FaizEkle ve limit testi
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

            // 5) OgrenciHesabi 2000 TL sınırı testi
            Console.WriteLine($"Öğrenci (bakiye 3000 TL) çekim limiti: {ogrenci.CekimLimiti():N2} TL");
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

            // 6) IAranabilir testi
            IAranabilir aranan = vadesiz;
            Console.WriteLine("Arama ('tr0001'): " + aranan.Eslesir("tr0001"));
            Console.WriteLine("Arama ('yılmaz'): " + aranan.Eslesir("yılmaz"));
            Console.WriteLine("Arama ('ayşe'): " + aranan.Eslesir("ayşe"));
            Console.WriteLine();

            // 7) Doğrulama ve Kapat() testleri
            try
            {
                Musteri m = new Musteri("   ", "11111111111");
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Boş ad yakalandı -> " + ex.Message);
            }

            try
            {
                Musteri m = new Musteri("Mehmet", "123");
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Eksik TC yakalandı -> " + ex.Message);
            }

            try
            {
                VadesizHesap vh = new VadesizHesap("TR0004", musteri1, -100m, 0m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Negatif ek hesap yakalandı -> " + ex.Message);
            }

            try
            {
                BirikimHesabi bh = new BirikimHesabi("TR0005", musteri1, -5m, 100m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Negatif faiz yakalandı -> " + ex.Message);
            }

            try
            {
                OgrenciHesabi oh = new OgrenciHesabi("TR0006", musteri2, "  ", 100m);
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Boş okul yakalandı -> " + ex.Message);
            }

            try
            {
                vadesiz.Kapat();
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine("Eksili hesap kapatma yakalandı -> " + ex.Message);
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
                Console.WriteLine("Kapalı hesaba yatırma yakalandı -> " + ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("=== TÜM TESTLER TAMAMLANDI ===");
            Console.ReadLine();
        }
    }
}