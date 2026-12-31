namespace BiletPlatformu.Domain.Fiyatlandirma;

/// <summary>Bilet başına ödenecek tutar ve bu tutarı belirleyen kuralın adı.</summary>
public record FiyatSonucu(decimal Tutar, string KuralAdi);
