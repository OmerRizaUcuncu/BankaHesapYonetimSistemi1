using System;
using BankaHesapYonetimSistemi.Arayuzler;
using BankaHesapYonetimSistemi.Hatalar;
using BankaHesapYonetimSistemi.Modeller;

namespace BankaHesapYonetimSistemi
{
    
    
    internal class GeciciTestHesabi : Hesap
    {
        public GeciciTestHesabi(string hesapNo, Musteri sahip, decimal baslangicBakiye = 0)
            : base(hesapNo, sahip, baslangicBakiye)
        {
        }

        public override decimal CekimLimiti()
        {
            return Bakiye;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 3. ve 4. GÜN TESTİ BAŞLADI ===");
            Console.WriteLine();

            
            Musteri musteri1 = new Musteri("Ahmet Yılmaz", "12345678901");
            GeciciTestHesabi hesap1 = new GeciciTestHesabi("TR0001", musteri1, 1000m);
            musteri1.HesapEkle(hesap1);

            Console.WriteLine(musteri1);
            Console.WriteLine(hesap1);
            Console.WriteLine();

            
            hesap1.ParaYatir(500m);
            Console.WriteLine("500 TL yatırıldı. Yeni bakiye: " + hesap1.Bakiye.ToString("N2") + " TL");

            hesap1.ParaCek(400m);
            Console.WriteLine("400 TL çekildi. Yeni bakiye: " + hesap1.Bakiye.ToString("N2") + " TL");
            Console.WriteLine();

            
            IAranabilir aranan = hesap1;
            Console.WriteLine("Arama ('tr0001'): " + aranan.Eslesir("tr0001"));
            Console.WriteLine("Arama ('yılmaz'): " + aranan.Eslesir("yılmaz"));
            Console.WriteLine("Arama ('ayşe'): " + aranan.Eslesir("ayşe"));
            Console.WriteLine();

            
            Console.WriteLine("Doğrulama Testleri:");
            try
            {
                hesap1.ParaYatir(-50m);
            }
            catch (GecersizIslemException hata)
            {
                Console.WriteLine("Negatif yatırma -> " + hata.Message);
            }

            try
            {
                hesap1.ParaCek(5000m);
            }
            catch (GecersizIslemException hata)
            {
                Console.WriteLine("Limit aşımı -> " + hata.Message);
            }

            try
            {
                hesap1.Kapat();
            }
            catch (GecersizIslemException hata)
            {
                Console.WriteLine("Bakiyeli kapatma -> " + hata.Message);
            }

            try
            {
                GeciciTestHesabi hatali = new GeciciTestHesabi("   ", musteri1, 100m);
            }
            catch (GecersizIslemException hata)
            {
                Console.WriteLine("Boş hesap no -> " + hata.Message);
            }
            Console.WriteLine();

            
            hesap1.ParaCek(1100m);
            hesap1.Kapat();
            Console.WriteLine("Kapatma sonrası: " + hesap1.Durum);

            try
            {
                hesap1.ParaYatir(100m);
            }
            catch (GecersizIslemException hata)
            {
                Console.WriteLine("Kapalı hesaba yatırma -> " + hata.Message);
            }

            
            GeciciTestHesabi hesap2 = new GeciciTestHesabi("TR0002", musteri1);
            musteri1.HesapEkle(hesap2);
            Console.WriteLine();
            Console.WriteLine("Yeni hesap Id (2 olmalı): #" + hesap2.Id + " | Toplam hesap: " + musteri1.Hesaplar.Count);

            Console.WriteLine();
            Console.WriteLine("=== TEST TAMAMLANDI ===");
        }
    }
}