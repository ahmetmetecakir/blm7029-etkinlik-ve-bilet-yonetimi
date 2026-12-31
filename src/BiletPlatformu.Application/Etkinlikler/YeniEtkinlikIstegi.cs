namespace BiletPlatformu.Application.Etkinlikler;

public record YeniEtkinlikIstegi(
    string Ad,
    string Aciklama,
    string Mekan,
    DateTime Baslangic,
    decimal TemelFiyat,
    int SiraSayisi,
    int SiraBasinaKoltuk);
