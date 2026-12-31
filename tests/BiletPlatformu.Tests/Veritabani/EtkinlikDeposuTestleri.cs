using BiletPlatformu.Domain.Etkinlikler;
using BiletPlatformu.Infrastructure.Veritabani;
using BiletPlatformu.Tests.Ortak;

namespace BiletPlatformu.Tests.Veritabani;

public sealed class EtkinlikDeposuTestleri : IDisposable
{
    private static readonly DateTime Simdi = new(2027, 1, 5, 12, 0, 0);

    private readonly BellekVeritabani _veritabani = new();

    public void Dispose() => _veritabani.Dispose();

    private static Etkinlik Yarat(string ad, DateTime baslangic) => new(ad, "", "Salon", baslangic, 149.90m, 2, 11);

    private async Task EkleAsync(params Etkinlik[] etkinlikler)
    {
        await using var db = _veritabani.YeniBaglam();
        foreach (var etkinlik in etkinlikler)
            await new EtkinlikDeposu(db).EkleAsync(etkinlik);
    }

    [Fact]
    public async Task Etkinlik_fiyati_ve_sirali_koltuklariyla_geri_okunur()
    {
        var kaydedilen = Yarat("Konser", Simdi.AddDays(1));
        await EkleAsync(kaydedilen);

        await using var db = _veritabani.YeniBaglam();
        var okunan = await new EtkinlikDeposu(db).GetirAsync(kaydedilen.Id);

        Assert.NotNull(okunan);
        Assert.Equal(149.90m, okunan.TemelFiyat);
        Assert.Equal(Simdi.AddDays(1), okunan.Baslangic);
        Assert.Equal(kaydedilen.Koltuklar.Select(k => k.Kod), okunan.Koltuklar.Select(k => k.Kod));
    }

    [Fact]
    public async Task Olmayan_etkinlik_icin_null_doner()
    {
        await using var db = _veritabani.YeniBaglam();

        Assert.Null(await new EtkinlikDeposu(db).GetirAsync(999));
    }

    [Fact]
    public async Task Yaklasanlar_gecmisi_icermez_ve_tarihe_gore_siralanir()
    {
        await EkleAsync(
            Yarat("Uzak", Simdi.AddDays(30)), Yarat("Geçmiş", Simdi.AddDays(-1)), Yarat("Yakın", Simdi.AddDays(2)));

        await using var db = _veritabani.YeniBaglam();
        var yaklasanlar = await new EtkinlikDeposu(db).YaklasanlariGetirAsync(Simdi);

        Assert.Equal(["Yakın", "Uzak"], yaklasanlar.Select(e => e.Ad));
    }

    [Fact]
    public async Task Ornek_veriler_ikinci_acilista_tekrar_eklenmez()
    {
        for (var acilis = 0; acilis < 2; acilis++)
        {
            await using var baglam = _veritabani.YeniBaglam();
            await new VeritabaniHazirlayici(baglam, new SabitSaat(Simdi)).HazirlaAsync();
        }

        await using var db = _veritabani.YeniBaglam();
        Assert.Equal(3, (await new EtkinlikDeposu(db).YaklasanlariGetirAsync(Simdi)).Count);
    }
}
