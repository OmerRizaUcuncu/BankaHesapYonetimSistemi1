# Banka ve Hesap Yönetim Sistemi

C# Nesne Yönelimli Programlama dönem ödevi kapsamında geliştirilen konsol uygulamasıdır.

## Seçilen Konu
**Ödev 3: Banka ve Hesap Yönetim Sistemi** — Müşterilerin ve farklı hesap türlerinin (Vadesiz, Birikim, Öğrenci) yönetildiği, para yatırma/çekme işlemlerinin ve müşteri bazlı toplam bakiye raporunun sunulduğu konsol uygulaması.

## Öğrenci Bilgileri
- **Ad Soyad:** Ömer Rıza Üçüncü
- **Öğrenci No:**251109028
- **GitHub Kullanıcı Adı:** `OmerRızaUcuncu`
- **Üniversite / Bölüm:** Karamanoğlu Mehmetbey Üniversitesi — Yazılım Geliştirme

## Çalıştırma Adımları
1. Bu depoyu bilgisayarınıza indirin veya Visual Studio üzerinden klonlayın.
2. `BankaHesapYonetimSistemi.csproj` dosyasını Visual Studio ile açın.
3. Üst menüden **Hata Ayıklama > Hata Ayıklamadan Başlat** (`Ctrl + F5`) seçeneğiyle konsol uygulamasını çalıştırın.

Gereksinim: .NET 8.0 veya üzeri.

## Sınıf Yapısı
- **`IAranabilir` (`Arayuzler/`):** `bool Eslesir(string metin)` metodunu tanımlayan arama arayüzü.
- **`GecersizIslemException` (`Hatalar/`):** İş kuralı ihlallerinde fırlatılan özel hata sınıfı.
- **`HesapDurumu` (`Modeller/`):** `Aktif` ve `Kapali` durumlarını tutan enum *(planlandı)*.
- **`Musteri` (`Modeller/`):** Müşteri bilgilerini ve hesap listesini tutan sınıf *(planlandı)*.
- **`Hesap` (`Modeller/`):** Tüm hesap türlerinin türediği soyut temel sınıf *(planlandı)*.
- **`VadesizHesap`, `BirikimHesabi`, `OgrenciHesabi` (`Modeller/`):** Hesap alt sınıfları *(planlandı)*.
- **`Banka` (`Servisler/`):** Müşteri, hesap, işlem ve rapor kurallarını yöneten sınıf *(planlandı)*.
- **`Program.cs`:** Konsol menüsü ve kullanıcı etkileşimi *(güncellenecek)*.

## Görev Dağılımı
- **Ömer Rıza Üçüncü:** Arayüz, özel hata sınıfı, model sınıfları, banka servis katmanı, konsol menüsü ve dokümantasyon.