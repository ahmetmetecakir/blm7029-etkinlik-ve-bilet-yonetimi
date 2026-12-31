using BiletPlatformu.Domain.Ortak;

namespace BiletPlatformu.Domain.Etkinlikler;

public class Etkinlik
{
    /// <summary>Sıralar A-Z harfleriyle adlandırıldığı için üst sınır 26'dır.</summary>
    public const int EnFazlaSira = 26;
    public const int EnFazlaSiraBasinaKoltuk = 30;

    private readonly List<Koltuk> _koltuklar = [];

    public int Id { get; private set; }
    public string Ad { get; private set; } = "";
    public string Aciklama { get; private set; } = "";
    public string Mekan { get; private set; } = "";
    public DateTime Baslangic { get; private set; }
    public decimal TemelFiyat { get; private set; }

    public IReadOnlyList<Koltuk> Koltuklar => _koltuklar;

    private Etkinlik() { }

    public Etkinlik(
        string ad,
        string aciklama,
        string mekan,
        DateTime baslangic,
        decimal temelFiyat,
        int siraSayisi,
        int siraBasinaKoltuk)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new IsKuraliException("Etkinlik adı boş olamaz.");
        if (string.IsNullOrWhiteSpace(mekan))
            throw new IsKuraliException("Mekân boş olamaz.");
        if (temelFiyat < 0)
            throw new IsKuraliException("Fiyat negatif olamaz.");

        Ad = ad.Trim();
        Aciklama = aciklama.Trim();
        Mekan = mekan.Trim();
        Baslangic = baslangic;
        TemelFiyat = temelFiyat;
        KoltukPlaniniOlustur(siraSayisi, siraBasinaKoltuk);
    }

    private void KoltukPlaniniOlustur(int siraSayisi, int siraBasinaKoltuk)
    {
        if (siraSayisi is < 1 or > EnFazlaSira)
            throw new IsKuraliException($"Sıra sayısı 1 ile {EnFazlaSira} arasında olmalı.");
        if (siraBasinaKoltuk is < 1 or > EnFazlaSiraBasinaKoltuk)
            throw new IsKuraliException($"Sıra başına koltuk 1 ile {EnFazlaSiraBasinaKoltuk} arasında olmalı.");

        for (var sira = 0; sira < siraSayisi; sira++)
            for (var no = 1; no <= siraBasinaKoltuk; no++)
                _koltuklar.Add(new Koltuk((char)('A' + sira), no));
    }
}
