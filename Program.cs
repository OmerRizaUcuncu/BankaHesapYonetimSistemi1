using System;
using System.Collections.Generic;
using BankaHesapYonetimSistemi.Hatalar;
using BankaHesapYonetimSistemi.Modeller;
using BankaHesapYonetimSistemi.Servisler;

namespace BankaHesapYonetimSistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Banka banka = new Banka();

            // 11. Gün: Program açıldığında örnek müşteri ve hesapları otomatik yükle
            OrnekVerileriYukle(banka);

            bool devam = true;

            while (devam)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("     BANKA VE HESAP YÖNETİM SİSTEMİ       ");
                Console.WriteLine("==========================================");
                Console.WriteLine("1 - Müşteri Ekle");
                Console.WriteLine("2 - Hesap Aç");
                Console.WriteLine("3 - Müşterileri Listele");
                Console.WriteLine("4 - Tüm Hesapları Listele");
                Console.WriteLine("5 - Hesap Ara (Ad, TC veya Hesap No)");
                Console.WriteLine("6 - Para Yatır");
                Console.WriteLine("7 - Para Çek");
                Console.WriteLine("8 - Hesap Kapat");
                Console.WriteLine("9 - Birikim Hesabına Faiz Ekle");
                Console.WriteLine("R - Müşteri Bakiye Raporu");
                Console.WriteLine("0 - Çıkış");
                Console.WriteLine("==========================================");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine()?.Trim().ToUpper();
                Console.WriteLine();

                try
                {
                    switch (secim)
                    {
                        case "1":
                            MusteriEkleEkrani(banka);
                            break;
                        case "2":
                            HesapAcEkrani(banka);
                            break;
                        case "3":
                            MusterileriListele(banka);
                            break;
                        case "4":
                            HesaplariListele(banka);
                            break;
                        case "5":
                            HesapAraEkrani(banka);
                            break;
                        case "6":
                            ParaYatirEkrani(banka);
                            break;
                        case "7":
                            ParaCekEkrani(banka);
                            break;
                        case "8":
                            HesapKapatEkrani(banka);
                            break;
                        case "9":
                            FaizEkleEkrani(banka);
                            break;
                        case "R":
                            Console.WriteLine(banka.MusteriBakiyeRaporu());
                            break;
                        case "0":
                            Console.WriteLine("Sistemden çıkılıyor. İyi günler!");
                            devam = false;
                            break;
                        default:
                            Console.WriteLine("Geçersiz seçim! Lütfen menüdeki değerlerden birini girin.");
                            break;
                    }
                }
                catch (GecersizIslemException ex)
                {
                    Console.WriteLine("İşlem Hatası: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Beklenmeyen Hata: " + ex.Message);
                }

                if (devam)
                {
                    Console.WriteLine();
                    Console.Write("Menüye dönmek için Enter'a basın...");
                    Console.ReadLine();
                }
            }
        }

        // --- 1: Müşteri Ekle ---
        static void MusteriEkleEkrani(Banka banka)
        {
            Console.WriteLine("--- YENİ MÜŞTERİ EKLE ---");
            Console.Write("Ad Soyad: ");
            string adSoyad = Console.ReadLine();

            Console.Write("TC Kimlik No (11 hane): ");
            string tc = Console.ReadLine();

            Musteri yeni = new Musteri(adSoyad, tc);
            banka.MusteriEkle(yeni);

            Console.WriteLine("Müşteri başarıyla eklendi: " + yeni);
        }

        // --- 2: Hesap Aç ---
        static void HesapAcEkrani(Banka banka)
        {
            Console.WriteLine("--- YENİ HESAP AÇ ---");
            if (banka.Musteriler.Count == 0)
            {
                Console.WriteLine("Önce en az bir müşteri eklemelisiniz.");
                return;
            }

            MusterileriListele(banka);
            Console.WriteLine();
            int musteriId = TamSayiAl("Hesap açılacak Müşteri ID: ");

            Musteri secilenMusteri = null;
            foreach (Musteri m in banka.Musteriler)
            {
                if (m.Id == musteriId)
                {
                    secilenMusteri = m;
                    break;
                }
            }

            if (secilenMusteri == null)
            {
                throw new GecersizIslemException("Belirtilen ID (" + musteriId + ") ile müşteri bulunamadı.");
            }

            Console.Write("Hesap No (örn. TR0004): ");
            string hesapNo = Console.ReadLine();

            decimal baslangicBakiye = OndalikSayiAl("Başlangıç Bakiyesi (TL): ");

            Console.WriteLine("Hesap Türü Seçin:");
            Console.WriteLine("1 - Vadesiz Hesap");
            Console.WriteLine("2 - Birikim Hesabı");
            Console.WriteLine("3 - Öğrenci Hesabı");
            Console.Write("Tür seçimi: ");
            string tur = Console.ReadLine()?.Trim();

            Hesap yeniHesap;

            if (tur == "1")
            {
                decimal ekHesapLimiti = OndalikSayiAl("Ek Hesap Limiti (TL): ");
                yeniHesap = new VadesizHesap(hesapNo, secilenMusteri, ekHesapLimiti, baslangicBakiye);
            }
            else if (tur == "2")
            {
                decimal faizOrani = OndalikSayiAl("Yıllık Faiz Oranı (%): ");
                yeniHesap = new BirikimHesabi(hesapNo, secilenMusteri, faizOrani, baslangicBakiye);
            }
            else if (tur == "3")
            {
                Console.Write("Okul Adı: ");
                string okulAdi = Console.ReadLine();
                yeniHesap = new OgrenciHesabi(hesapNo, secilenMusteri, okulAdi, baslangicBakiye);
            }
            else
            {
                throw new GecersizIslemException("Geçersiz hesap türü seçtiniz.");
            }

            banka.HesapAc(yeniHesap);
            Console.WriteLine("Hesap başarıyla açıldı: " + yeniHesap);
        }

        // --- 3: Müşterileri Listele ---
        static void MusterileriListele(Banka banka)
        {
            Console.WriteLine("--- KAYITLI MÜŞTERİLER ---");
            if (banka.Musteriler.Count == 0)
            {
                Console.WriteLine("Kayıtlı müşteri bulunmamaktadır.");
                return;
            }

            foreach (Musteri m in banka.Musteriler)
            {
                Console.WriteLine($"{m} | Hesap Sayısı: {m.Hesaplar.Count}");
            }
        }

        // --- 4: Tüm Hesapları Listele ---
        static void HesaplariListele(Banka banka)
        {
            Console.WriteLine("--- TÜM HESAPLAR ---");
            if (banka.Hesaplar.Count == 0)
            {
                Console.WriteLine("Kayıtlı hesap bulunmamaktadır.");
                return;
            }

            foreach (Hesap h in banka.Hesaplar)
            {
                Console.WriteLine(h);
            }
        }

        // --- 5: Hesap Ara ---
        static void HesapAraEkrani(Banka banka)
        {
            Console.WriteLine("--- HESAP ARA ---");
            Console.Write("Aranacak metin (Ad, TC veya Hesap No): ");
            string metin = Console.ReadLine();

            List<Hesap> bulunanlar = banka.Ara(metin);

            if (bulunanlar.Count == 0)
            {
                Console.WriteLine("Aramanızla eşleşen hesap bulunamadı.");
                return;
            }

            Console.WriteLine($"{bulunanlar.Count} hesap bulundu:");
            foreach (Hesap h in bulunanlar)
            {
                Console.WriteLine(h);
            }
        }

        // --- 6: Para Yatır ---
        static void ParaYatirEkrani(Banka banka)
        {
            Console.WriteLine("--- PARA YATIR ---");
            HesaplariListele(banka);
            Console.WriteLine();

            int hesapId = TamSayiAl("Para yatırılacak Hesap ID: ");
            decimal tutar = OndalikSayiAl("Yatırılacak tutar (TL): ");

            banka.ParaYatir(hesapId, tutar);
            Console.WriteLine("Para yatırma işlemi tamamlandı.");
        }

        // --- 7: Para Çek ---
        static void ParaCekEkrani(Banka banka)
        {
            Console.WriteLine("--- PARA ÇEK ---");
            HesaplariListele(banka);
            Console.WriteLine();

            int hesapId = TamSayiAl("Para çekilecek Hesap ID: ");
            decimal tutar = OndalikSayiAl("Çekilecek tutar (TL): ");

            banka.ParaCek(hesapId, tutar);
            Console.WriteLine("Para çekme işlemi tamamlandı.");
        }

        // --- 8: Hesap Kapat ---
        static void HesapKapatEkrani(Banka banka)
        {
            Console.WriteLine("--- HESAP KAPAT ---");
            HesaplariListele(banka);
            Console.WriteLine();

            int hesapId = TamSayiAl("Kapatılacak Hesap ID: ");
            banka.HesapKapat(hesapId);
            Console.WriteLine("Hesap başarıyla kapatıldı.");
        }

        // --- 9: Faiz Ekle ---
        static void FaizEkleEkrani(Banka banka)
        {
            Console.WriteLine("--- BİRİKİM HESABINA FAİZ EKLE ---");
            HesaplariListele(banka);
            Console.WriteLine();

            int hesapId = TamSayiAl("Faiz eklenecek Birikim Hesabı ID: ");
            banka.FaizEkle(hesapId);
            Console.WriteLine("Aylık faiz başarıyla eklendi.");
        }

        // --- Güvenli Sayı Okuma Yardımcıları (TryParse) ---
        static int TamSayiAl(string mesaj)
        {
            Console.Write(mesaj);
            string giris = Console.ReadLine();

            if (!int.TryParse(giris, out int sayi))
            {
                throw new GecersizIslemException("Geçersiz sayı girişi! Lütfen tam sayı girin.");
            }

            return sayi;
        }

        static decimal OndalikSayiAl(string mesaj)
        {
            Console.Write(mesaj);
            string giris = Console.ReadLine();

            if (!decimal.TryParse(giris, out decimal sayi))
            {
                throw new GecersizIslemException("Geçersiz tutar girişi! Lütfen sayısal bir değer girin.");
            }

            return sayi;
        }

        static void OrnekVerileriYukle(Banka banka)
        {
            Musteri m1 = new Musteri("Ahmet Yılmaz", "12345678901");
            Musteri m2 = new Musteri("Ayşe Demir", "98765432109");

            banka.MusteriEkle(m1);
            banka.MusteriEkle(m2);

            banka.HesapAc(new VadesizHesap("TR0001", m1, 1000m, 2500m));
            banka.HesapAc(new BirikimHesabi("TR0002", m1, 24m, 5000m));
            banka.HesapAc(new OgrenciHesabi("TR0003", m2, "Karamanoğlu Mehmetbey Üniversitesi", 1500m));
        }
    }
}