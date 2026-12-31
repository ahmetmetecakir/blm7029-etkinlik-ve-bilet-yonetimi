namespace BiletPlatformu.Tests.Ortak;

/// <summary>Zamana bağlı kuralları tekrarlanabilir biçimde test etmek için sabit saat.</summary>
public class SabitSaat(DateTime simdi) : TimeProvider
{
    public DateTime Simdi { get; set; } = simdi;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => new(Simdi, TimeSpan.Zero);
}
