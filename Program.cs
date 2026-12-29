using GorevProjeTakıp.Hatalar;
using GorevProjeTakıp.Modeller;
using GorevProjeTakıp.Servisler;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var proje = new Proje("Yazılım Ekibi Görev Takip");

// Örnek başlangıç verileri
var c1 = new Calisan("Ahmet Yılmaz", "Backend Geliştirici");
var c2 = new Calisan("Zeynep Kaya", "Frontend Geliştirici");
proje.CalisanEkle(c1);
proje.CalisanEkle(c2);

var g1 = new Gorev("Giriş ekranı API", "JWT doğrulama servisi yazılacak.", "Yüksek");
var h1 = new HataKaydi("Ödeme sayfası hatası", "Sepet boşken onay butonu aktif kalıyor.", "Kritik", DateTime.Today.AddDays(-5));
var a1 = new Arastirma("Önbellek çözümleri", "Redis ve MemoryCache performans karşılaştırması.", "Altyapı");

proje.IsEkle(g1);
proje.IsEkle(h1);
proje.IsEkle(a1);
proje.IsAta(g1.Id, c1.Id);
proje.IsAta(h1.Id, c2.Id);

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"=== {proje.Ad} ===");
    Console.WriteLine("1. Çalışanları Listele");
    Console.WriteLine("2. Yeni Çalışan Ekle");
    Console.WriteLine("3. İş Kalemlerini Listele");
    Console.WriteLine("4. Yeni İş Kalemi Ekle");
    Console.WriteLine("5. Çalışana İş Ata");
    Console.WriteLine("6. İşi Tamamla");
    Console.WriteLine("7. İş Ara");
    Console.WriteLine("8. Geciken İşleri Listele");
    Console.WriteLine("0. Çıkış");
    Console.Write("Seçiminiz: ");

    string? secim = Console.ReadLine()?.Trim();
    Console.WriteLine();

    if (secim == "0")
    {
        Console.WriteLine("Programdan çıkılıyor...");
        break;
    }

    try
    {
        switch (secim)
        {
            case "1":
                foreach (var calisan in proje.Calisanlar)
                    Console.WriteLine(calisan);
                break;

            case "2":
                Console.Write("Ad Soyad: ");
                string ad = Console.ReadLine() ?? "";
                Console.Write("Unvan: ");
                string unvan = Console.ReadLine() ?? "";
                var yeniCalisan = new Calisan(ad, unvan);
                proje.CalisanEkle(yeniCalisan);
                Console.WriteLine($"Eklendi: {yeniCalisan}");
                break;

            case "3":
                foreach (var isKalemi in proje.Isler)
                    Console.WriteLine(isKalemi);
                break;

            case "4":
                Console.WriteLine("Tür seçin: 1-Görev  2-Hata Kaydı  3-Araştırma");
                Console.Write("Tür: ");
                string? tur = Console.ReadLine()?.Trim();

                Console.Write("Başlık: ");
                string baslik = Console.ReadLine() ?? "";
                Console.Write("Açıklama: ");
                string aciklama = Console.ReadLine() ?? "";

                IsKalemi yeniIs;
                if (tur == "1")
                {
                    Console.Write("Öncelik (Düşük/Orta/Yüksek): ");
                    string oncelik = Console.ReadLine() ?? "Orta";
                    yeniIs = new Gorev(baslik, aciklama, oncelik);
                }
                else if (tur == "2")
                {
                    Console.Write("Etki Seviyesi (Düşük/Orta/Yüksek/Kritik): ");
                    string etki = Console.ReadLine() ?? "Yüksek";
                    yeniIs = new HataKaydi(baslik, aciklama, etki);
                }
                else if (tur == "3")
                {
                    Console.Write("Konu Alanı: ");
                    string konu = Console.ReadLine() ?? "Genel";
                    yeniIs = new Arastirma(baslik, aciklama, konu);
                }
                else
                {
                    throw new GecersizIslemException("Geçersiz iş türü seçildi.");
                }

                proje.IsEkle(yeniIs);
                Console.WriteLine($"Eklendi: {yeniIs}");
                break;

            case "5":
                Console.Write("Atanacak İş ID: ");
                if (!int.TryParse(Console.ReadLine(), out int isId))
                    throw new GecersizIslemException("Geçerli bir İş ID giriniz.");

                Console.Write("Çalışan ID: ");
                if (!int.TryParse(Console.ReadLine(), out int calisanId))
                    throw new GecersizIslemException("Geçerli bir Çalışan ID giriniz.");

                proje.IsAta(isId, calisanId);
                Console.WriteLine("İş başarıyla atandı.");
                break;

            case "6":
                Console.Write("Tamamlanacak İş ID: ");
                if (!int.TryParse(Console.ReadLine(), out int tamamlanacakId))
                    throw new GecersizIslemException("Geçerli bir İş ID giriniz.");

                proje.IsTamamla(tamamlanacakId);
                Console.WriteLine("İş tamamlandı olarak işaretlendi.");
                break;

            case "7":
                Console.Write("Aranacak kelime: ");
                string kelime = Console.ReadLine() ?? "";
                var sonuclar = proje.Ara(kelime);
                if (sonuclar.Count == 0)
                    Console.WriteLine("Eşleşen iş bulunamadı.");
                else
                    foreach (var s in sonuclar)
                        Console.WriteLine(s);
                break;

            case "8":
                var gecikenler = proje.GecikenIsler();
                if (gecikenler.Count == 0)
                    Console.WriteLine("Geciken iş bulunmuyor.");
                else
                    foreach (var g in gecikenler)
                        Console.WriteLine(g);
                break;

            default:
                Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                break;
        }
    }
    catch (GecersizIslemException ex)
    {
        Console.WriteLine($"HATA: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Beklenmeyen hata: {ex.Message}");
    }
}