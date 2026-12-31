using BiletPlatformu.Infrastructure.Veritabani;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BiletPlatformu.Tests.Ortak;

/// <summary>Bellekte çalışan gerçek SQLite; bağlantı açık kaldığı sürece veriler korunur.</summary>
public sealed class BellekVeritabani : IDisposable
{
    private readonly SqliteConnection _baglanti = new("Data Source=:memory:");

    public BellekVeritabani()
    {
        _baglanti.Open();
        using var db = YeniBaglam();
        db.Database.EnsureCreated();
    }

    public BiletDbContext YeniBaglam() =>
        new(new DbContextOptionsBuilder<BiletDbContext>().UseSqlite(_baglanti).Options);

    public void Dispose() => _baglanti.Dispose();
}
