using BiletPlatformu.Domain.Fiyatlandirma;
using BiletPlatformu.Domain.Ortak;

namespace BiletPlatformu.Tests.Fiyatlandirma;

/// <summary>
/// Yalnızca dışarıdan görülen davranışı test eder. Refactoring'den sonra aynı testler geçmelidir.
/// </summary>
public class FiyatServisiTestleri
{
    private static readonly DateTime Etkinlik = new(2027, 3, 31, 20, 0, 0);

    private static FiyatServisi ServisYarat() => new();

    private static FiyatSonucu Hesapla(
        decimal taban = 100, double gunKala = 10, bool ogrenci = false, int adet = 1) =>
        ServisYarat().EnUygunFiyat(new FiyatBaglami(taban, Etkinlik, Etkinlik.AddDays(-gunKala), ogrenci, adet));

    [Fact]
    public void Hicbir_indirim_yoksa_normal_fiyat_uygulanir() =>
        Assert.Equal(new FiyatSonucu(100, "Normal fiyat"), Hesapla());

    [Theory]
    [InlineData(31, 80)]
    [InlineData(30, 80)]
    [InlineData(29.99, 100)]
    public void Erken_kayit_otuz_gun_ve_oncesinde_gecerlidir(double gunKala, decimal beklenen) =>
        Assert.Equal(beklenen, Hesapla(gunKala: gunKala).Tutar);

    [Theory]
    [InlineData(4, 100)]
    [InlineData(5, 85)]
    [InlineData(6, 85)]
    public void Grup_indirimi_bes_biletten_baslar(int adet, decimal beklenen) =>
        Assert.Equal(beklenen, Hesapla(adet: adet).Tutar);

    [Fact]
    public void Ogrenci_yuzde_yirmi_bes_indirim_alir() =>
        Assert.Equal(new FiyatSonucu(75, "Öğrenci indirimi"), Hesapla(ogrenci: true));

    [Theory]
    [InlineData(40, true, 5, 75, "Öğrenci indirimi")]
    [InlineData(40, true, 1, 75, "Öğrenci indirimi")]
    [InlineData(10, true, 5, 75, "Öğrenci indirimi")]
    [InlineData(40, false, 5, 80, "Erken kayıt indirimi")]
    public void Indirimler_birlesmez_en_dusuk_fiyat_secilir(
        double gunKala, bool ogrenci, int adet, decimal tutar, string kural) =>
        Assert.Equal(new FiyatSonucu(tutar, kural), Hesapla(gunKala: gunKala, ogrenci: ogrenci, adet: adet));

    [Fact]
    public void Tutar_kurusa_yuvarlanir() => Assert.Equal(7.49m, Hesapla(taban: 9.99m, ogrenci: true).Tutar);

    [Fact]
    public void Ucretsiz_etkinlikte_indirim_adi_gosterilmez() =>
        Assert.Equal(new FiyatSonucu(0, "Normal fiyat"), Hesapla(taban: 0, gunKala: 40, ogrenci: true, adet: 5));

    [Fact]
    public void Negatif_fiyat_reddedilir() => Assert.Throws<IsKuraliException>(() => Hesapla(taban: -1));

    [Fact]
    public void Sifir_adet_reddedilir() => Assert.Throws<IsKuraliException>(() => Hesapla(adet: 0));
}
