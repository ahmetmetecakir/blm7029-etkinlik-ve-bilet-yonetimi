using BiletPlatformu.Domain.Etkinlikler;
using BiletPlatformu.Infrastructure.Veritabani;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BiletPlatformu.Infrastructure;

public static class AltyapiKayitlari
{
    public static IServiceCollection AltyapiyiEkle(this IServiceCollection servisler, string baglantiMetni)
    {
        servisler.AddDbContext<BiletDbContext>(secenekler => secenekler.UseSqlite(baglantiMetni));
        servisler.AddScoped<IEtkinlikDeposu, EtkinlikDeposu>();
        servisler.AddScoped<VeritabaniHazirlayici>();
        return servisler;
    }
}
