# Görev ve Proje Takip Sistemi

C# ve Nesne Yönelimli Programlama (OOP) prensipleri kullanılarak geliştirilmiş konsol tabanlı görev ve proje takip uygulamasıdır.

## Kullanılan Yapılar ve Özellikler
- **Soyut Sınıf ve Kalıtım:** `IsKalemi` soyut sınıfından türetilen `Gorev`, `HataKaydi` ve `Arastirma` sınıfları
- **Arayüz (Interface):** Arama işlemleri için `IAranabilir` arayüzü
- **Özel İstisna (Exception):** İş kuralı ihlalleri için `GecersizIslemException`
- **Enum:** İş durumları için `IsDurumu` (`Yapilacak`, `DevamEdiyor`, `Tamamlandi`)
- **İş Kuralları:** Çalışan başına en fazla 5 aktif iş sınırı, atanmamış işin tamamlanamaması, tamamlanmış işin yeniden atanamaması ve gecikme kontrolü

## Klasör Yapısı
- `Arayuzler/` — `IAranabilir.cs`
- `Hatalar/` — `GecersizIslemException.cs`
- `Modeller/` — `IsDurumu.cs`, `Calisan.cs`, `IsKalemi.cs`, `Gorev.cs`, `HataKaydi.cs`, `Arastirma.cs`
- `Servisler/` — `Proje.cs`
- `Program.cs` — Konsol menüsü ve uygulama akışı

## Çalıştırma
Visual Studio'da `GorevProjeTakıp.slnx` dosyasını açıp **Başlat (F5)** tuşuna basmanız yeterlidir (.NET 10.0).
