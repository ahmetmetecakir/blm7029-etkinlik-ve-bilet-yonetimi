using BiletPlatformu.Application.Etkinlikler;
using BiletPlatformu.Domain.Etkinlikler;

namespace BiletPlatformu.Tests.Mimari;

/// <summary>D5: iş kuralları veritabanını ve arayüzü tanımamalı.</summary>
public class KatmanBagimlilikTestleri
{
    private static IEnumerable<string> Bagimliliklar(Type tip) =>
        tip.Assembly.GetReferencedAssemblies()
            .Select(a => a.Name!)
            .Where(ad => ad.StartsWith("BiletPlatformu.") || ad.StartsWith("Microsoft."));

    [Fact]
    public void Domain_hicbir_katmana_ve_kutuphaneye_bagimli_degildir() =>
        Assert.Empty(Bagimliliklar(typeof(Etkinlik)));

    [Fact]
    public void Application_yalnizca_Domain_katmanina_bagimlidir() =>
        Assert.Equal(["BiletPlatformu.Domain"], Bagimliliklar(typeof(EtkinlikServisi)));
}
