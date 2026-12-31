using BiletPlatformu.Domain.Ortak;

namespace BiletPlatformu.Domain.Fiyatlandirma;

public class FiyatServisi
{
    /// <summary>İndirimler birleşmez; hak edilenler arasından en düşük fiyatı veren uygulanır.</summary>
    public FiyatSonucu EnUygunFiyat(FiyatBaglami baglam)
    {
        if (baglam.TabanFiyat < 0)
            throw new IsKuraliException("Fiyat negatif olamaz.");
        if (baglam.Adet < 1)
            throw new IsKuraliException("En az bir bilet seçilmeli.");

        var tutar = baglam.TabanFiyat;
        var kuralAdi = "Normal fiyat";

        if (baglam.EtkinlikBaslangici - baglam.SatinAlmaAni >= TimeSpan.FromDays(30))
        {
            var erkenKayit = Math.Round(baglam.TabanFiyat * 0.80m, 2, MidpointRounding.AwayFromZero);
            if (erkenKayit < tutar)
            {
                tutar = erkenKayit;
                kuralAdi = "Erken kayıt indirimi";
            }
        }

        if (baglam.OgrenciMi)
        {
            var ogrenci = Math.Round(baglam.TabanFiyat * 0.75m, 2, MidpointRounding.AwayFromZero);
            if (ogrenci < tutar)
            {
                tutar = ogrenci;
                kuralAdi = "Öğrenci indirimi";
            }
        }

        if (baglam.Adet >= 5)
        {
            var grup = Math.Round(baglam.TabanFiyat * 0.85m, 2, MidpointRounding.AwayFromZero);
            if (grup < tutar)
            {
                tutar = grup;
                kuralAdi = "Grup indirimi";
            }
        }

        return new FiyatSonucu(tutar, kuralAdi);
    }
}
