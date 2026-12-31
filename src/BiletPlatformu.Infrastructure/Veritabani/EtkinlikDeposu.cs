using BiletPlatformu.Domain.Etkinlikler;
using Microsoft.EntityFrameworkCore;

namespace BiletPlatformu.Infrastructure.Veritabani;

public class EtkinlikDeposu(BiletDbContext db) : IEtkinlikDeposu
{
    public async Task<IReadOnlyList<Etkinlik>> YaklasanlariGetirAsync(DateTime simdi) =>
        await db.Etkinlikler
            .AsNoTracking()
            .Include(e => e.Koltuklar)
            .Where(e => e.Baslangic > simdi)
            .OrderBy(e => e.Baslangic)
            .ToListAsync();

    public Task<Etkinlik?> GetirAsync(int id) =>
        db.Etkinlikler
            .Include(e => e.Koltuklar.OrderBy(k => k.Sira).ThenBy(k => k.No))
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task EkleAsync(Etkinlik etkinlik)
    {
        db.Etkinlikler.Add(etkinlik);
        await db.SaveChangesAsync();
    }
}
