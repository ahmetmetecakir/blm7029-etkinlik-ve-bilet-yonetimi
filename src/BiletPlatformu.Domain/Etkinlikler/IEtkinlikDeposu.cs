namespace BiletPlatformu.Domain.Etkinlikler;

public interface IEtkinlikDeposu
{
    /// <summary>Verilen andan sonra başlayan etkinlikler, en yakın tarihli önce.</summary>
    Task<IReadOnlyList<Etkinlik>> YaklasanlariGetirAsync(DateTime simdi);

    /// <summary>Etkinliği koltuklarıyla birlikte getirir; yoksa null döner.</summary>
    Task<Etkinlik?> GetirAsync(int id);

    Task EkleAsync(Etkinlik etkinlik);
}
