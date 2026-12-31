using BiletPlatformu.Domain.Etkinlikler;
using BiletPlatformu.Domain.Ortak;

namespace BiletPlatformu.Tests.Etkinlikler;

public class EtkinlikTestleri
{
    private static Etkinlik Yarat(
        string ad = "Konser", string mekan = "Salon", decimal fiyat = 100, int sira = 2, int koltuk = 3) =>
        new(ad, "", mekan, new DateTime(2027, 3, 1), fiyat, sira, koltuk);

    [Fact]
    public void Koltuk_plani_sira_ve_numaraya_gore_olusur()
    {
        var etkinlik = Yarat(sira: 2, koltuk: 3);

        Assert.Equal(["A1", "A2", "A3", "B1", "B2", "B3"], etkinlik.Koltuklar.Select(k => k.Kod));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(Etkinlik.EnFazlaSira, Etkinlik.EnFazlaSiraBasinaKoltuk)]
    public void Sinirdaki_koltuk_planlari_kabul_edilir(int sira, int koltuk) =>
        Assert.Equal(sira * koltuk, Yarat(sira: sira, koltuk: koltuk).Koltuklar.Count);

    [Theory]
    [InlineData(0, 5)]
    [InlineData(Etkinlik.EnFazlaSira + 1, 5)]
    [InlineData(5, 0)]
    [InlineData(5, Etkinlik.EnFazlaSiraBasinaKoltuk + 1)]
    public void Sinir_disi_koltuk_plani_reddedilir(int sira, int koltuk) =>
        Assert.Throws<IsKuraliException>(() => Yarat(sira: sira, koltuk: koltuk));

    [Fact]
    public void Bos_ad_reddedilir() => Assert.Throws<IsKuraliException>(() => Yarat(ad: "  "));

    [Fact]
    public void Bos_mekan_reddedilir() => Assert.Throws<IsKuraliException>(() => Yarat(mekan: ""));

    [Fact]
    public void Negatif_fiyat_reddedilir() => Assert.Throws<IsKuraliException>(() => Yarat(fiyat: -1));

    [Fact]
    public void Ucretsiz_etkinlik_olusturulabilir() => Assert.Equal(0, Yarat(fiyat: 0).TemelFiyat);
}
