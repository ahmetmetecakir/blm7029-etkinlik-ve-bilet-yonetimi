using BiletPlatformu.Domain.Etkinlikler;
using BiletPlatformu.Domain.Ortak;

namespace BiletPlatformu.Application.Etkinlikler;

public class EtkinlikServisi(IEtkinlikDeposu depo, TimeProvider saat)
{
    private DateTime Simdi => saat.GetLocalNow().DateTime;

    public Task<IReadOnlyList<Etkinlik>> YaklasanlariListeleAsync() => depo.YaklasanlariGetirAsync(Simdi);

    public Task<Etkinlik?> GetirAsync(int id) => depo.GetirAsync(id);

    public async Task<Etkinlik> OlusturAsync(YeniEtkinlikIstegi istek)
    {
        if (istek.Baslangic <= Simdi)
            throw new IsKuraliException("Etkinlik tarihi gelecekte olmalı.");

        var etkinlik = new Etkinlik(
            istek.Ad,
            istek.Aciklama,
            istek.Mekan,
            istek.Baslangic,
            istek.TemelFiyat,
            istek.SiraSayisi,
            istek.SiraBasinaKoltuk);

        await depo.EkleAsync(etkinlik);
        return etkinlik;
    }
}
