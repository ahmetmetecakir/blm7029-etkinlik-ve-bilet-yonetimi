using BiletPlatformu.Application.Etkinlikler;
using BiletPlatformu.Domain.Etkinlikler;
using BiletPlatformu.Domain.Ortak;
using BiletPlatformu.Tests.Ortak;

namespace BiletPlatformu.Tests.Etkinlikler;

public class EtkinlikServisiTestleri
{
    private static readonly DateTime Simdi = new(2027, 1, 5, 12, 0, 0);

    private readonly BellekEtkinlikDeposu _depo = new();
    private readonly EtkinlikServisi _servis;

    public EtkinlikServisiTestleri() => _servis = new EtkinlikServisi(_depo, new SabitSaat(Simdi));

    private static YeniEtkinlikIstegi Istek(DateTime baslangic) =>
        new("Konser", "Açıklama", "Salon", baslangic, 250, 4, 5);

    [Fact]
    public async Task Gelecekteki_etkinlik_depoya_eklenir()
    {
        var etkinlik = await _servis.OlusturAsync(Istek(Simdi.AddDays(1)));

        Assert.Same(etkinlik, Assert.Single(_depo.Kayitlar));
        Assert.Equal(20, etkinlik.Koltuklar.Count);
    }

    [Fact]
    public async Task Gecmis_veya_su_anki_tarih_reddedilir()
    {
        await Assert.ThrowsAsync<IsKuraliException>(() => _servis.OlusturAsync(Istek(Simdi)));
        await Assert.ThrowsAsync<IsKuraliException>(() => _servis.OlusturAsync(Istek(Simdi.AddDays(-1))));

        Assert.Empty(_depo.Kayitlar);
    }

    private class BellekEtkinlikDeposu : IEtkinlikDeposu
    {
        public List<Etkinlik> Kayitlar { get; } = [];

        public Task<IReadOnlyList<Etkinlik>> YaklasanlariGetirAsync(DateTime simdi) =>
            Task.FromResult<IReadOnlyList<Etkinlik>>(Kayitlar.Where(e => e.Baslangic > simdi).ToList());

        public Task<Etkinlik?> GetirAsync(int id) => Task.FromResult(Kayitlar.FirstOrDefault(e => e.Id == id));

        public Task EkleAsync(Etkinlik etkinlik)
        {
            Kayitlar.Add(etkinlik);
            return Task.CompletedTask;
        }
    }
}
