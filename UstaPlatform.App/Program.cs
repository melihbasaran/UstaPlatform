using UstaPlatform.Domain;
using UstaPlatform.Infrastructure;

// 1. Test verilerini ve temel varlıkları oluştur 
Console.WriteLine("--- UstaPlatform Simulasyonu Başladı ---");
var tesisatci = new Usta { Id = 1, AdSoyad = "Ahmet Usta", UzmanlikAlani = "Tesisat", Puan = 9 };
var talep = new Talep
{
    Id = 101,
    Aciklama = "Mutfak musluğu sızdırıyor",
    Adres = "Arcadia, Menekşe Sk. No: 15/3",
    KayitZamani = DateTime.Now
};

// 2. Basit iş akışını çalıştır 
// Eşleştirme (En basit haliyle direkt atama) 
var isEmri = new IsEmri
{
    Id = 1001,
    KaynakTalep = talep,
    AtanmisUsta = tesisatci,
    PlanlananZaman = new DateTime(2025, 10, 26, 14, 0, 0) // Pazar günü
};

// 3. Fiyatlandırma motorunu eklenti klasörüyle başlat
// Uygulamanın çalıştığı dizinde bir "Plugins" klasörü arayacak
string pluginsPath = Path.Combine(AppContext.BaseDirectory, "Plugins");
if (!Directory.Exists(pluginsPath))
{
    Directory.CreateDirectory(pluginsPath);
}

Console.WriteLine($"\nEklenti (Plugin) DLL'leri şu klasörden okunacak: {pluginsPath}\n");
var fiyatMotoru = new PricingEngine(pluginsPath);

// 4. Fiyatı hesapla
isEmri.Fiyat = fiyatMotoru.CalculatePrice(isEmri);
Console.WriteLine($"\n==> Nihai Fiyat Hesaplandı: {isEmri.Fiyat:C}");

// 5. Ustanın takvimine ekle 
tesisatci.Program.Ekle(isEmri);
Console.WriteLine($"\n'{isEmri.KaynakTalep.Aciklama}' işi, {isEmri.AtanmisUsta.AdSoyad}'nin takvimine eklendi.");

// 6. Takvimden (Dizinleyici ile) kontrol et
var pazarGunuIsleri = tesisatci.Program[new DateOnly(2025, 10, 26)];
Console.WriteLine($"{new DateOnly(2025, 10, 26)} günündeki iş sayısı: {pazarGunuIsleri.Count}");
Console.WriteLine("--- Simulasyon Bitti ---");