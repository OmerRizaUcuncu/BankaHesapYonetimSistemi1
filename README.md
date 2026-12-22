# Banka ve Hesap Yönetim Sistemi (C# Console Application)

**Öğrenci:** Ömer Rıza  
**Öğrenci No:** 251109028 
**Bölüm:** Yazılım Geliştirme (Karamanoğlu Mehmetbey Üniversitesi)  

## Proje Hakkında
Nesne yönelimli programlama (OOP) ilkelerine uygun olarak geliştirilmiş, C# konsol tabanlı banka ve hesap yönetim uygulamasıdır.

## Sınıf ve Dosya Yapısı
- **`Arayuzler/IAranabilir.cs`**: Müşteri adı, TC veya hesap numarasına göre arama sözleşmesi.
- **`Hatalar/GecersizIslemException.cs`**: İş kuralı ihlallerinde fırlatılan özel istisna sınıfı.
- **`Modeller/HesapDurumu.cs`**: Hesap durumlarını tutan `enum` (`Aktif`, `Kapali`).
- **`Modeller/Musteri.cs`**: Otomatik ID atamalı, TC doğrulamalı müşteri sınıfı (en fazla 3 hesap).
- **`Modeller/Hesap.cs`**: Soyut (`abstract`) temel hesap sınıfı (`private set` bakiye, `ParaYatir`, `ParaCek`, `Kapat`).
- **`Modeller/VadesizHesap.cs`**: Ek hesap limitli vadesiz hesap.
- **`Modeller/BirikimHesabi.cs`**: Yıllık faiz oranlı ve `FaizEkle()` destekli birikim hesabı.
- **`Modeller/OgrenciHesabi.cs`**: Günlük/tek seferlik 2.000 TL çekim limitli öğrenci hesabı.
- **`Servisler/Banka.cs`**: Müşteri/hesap yönetimi, arama, para yatırma/çekme, kapatma, faiz ve `MusteriBakiyeRaporu()` işlemleri.
- **`Program.cs`**: Etkileşimli `0–9` ve `R` konsol menüsü ve açılışta otomatik örnek kayıtlar.

## Çalıştırma
Visual Studio'da projeyi açıp **`Ctrl + F5`** tuşlarına basarak konsol uygulamasını başlatabilirsiniz. Program açıldığında örnek 2 müşteri ve 3 farklı hesap türü otomatik olarak yüklenir.

## Menü Özeti
- `1` Müşteri Ekle
- `2` Hesap Aç
- `3` Müşterileri Listele
- `4` Tüm Hesapları Listele
- `5` Hesap Ara (Ad, TC veya Hesap No)
- `6` Para Yatır
- `7` Para Çek
- `8` Hesap Kapat
- `9` Birikim Hesabına Faiz Ekle
- `R` Müşteri Bakiye Raporu
- `0` Çıkış