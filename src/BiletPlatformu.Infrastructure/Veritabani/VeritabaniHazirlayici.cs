using BiletPlatformu.Domain.Etkinlikler;
using Microsoft.EntityFrameworkCore;

namespace BiletPlatformu.Infrastructure.Veritabani;

/// <summary>İlk açılışta tabloları kurar ve boş veritabanına örnek etkinlikleri ekler.</summary>
public class VeritabaniHazirlayici(BiletDbContext db, TimeProvider saat)
{
    public async Task HazirlaAsync()
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Etkinlikler.AnyAsync())
            return;

        db.Etkinlikler.AddRange(OrnekEtkinlikler(saat.GetLocalNow().Date));
        await db.SaveChangesAsync();
    }

    private static IEnumerable<Etkinlik> OrnekEtkinlikler(DateTime bugun) =>
    [
        new("Boğaz'da Caz Gecesi", "Beş kişilik topluluktan caz standartları ve yeni besteler.",
            "Göztepe Kültür Merkezi", bugun.AddDays(10).AddHours(20), 450, 8, 12),
        new("Yazılım Mimarisi Zirvesi", "Temiz mimari, mikroservis ve test edilebilir tasarım üzerine konuşmalar.",
            "Teknopark Konferans Salonu", bugun.AddDays(45).AddHours(9).AddMinutes(30), 800, 10, 14),
        new("Kısa Oyunlar Akşamı", "Tek perdelik üç oyun, aralarda oyuncularla söyleşi.",
            "Küçük Sahne", bugun.AddDays(3).AddHours(19).AddMinutes(30), 200, 5, 8),
    ];
}
