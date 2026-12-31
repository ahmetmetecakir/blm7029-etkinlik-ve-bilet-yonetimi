namespace BiletPlatformu.Domain.Fiyatlandirma;

/// <summary>Bir biletin fiyatını belirlemek için gereken bilgiler.</summary>
public record FiyatBaglami(
    decimal TabanFiyat,
    DateTime EtkinlikBaslangici,
    DateTime SatinAlmaAni,
    bool OgrenciMi,
    int Adet);
