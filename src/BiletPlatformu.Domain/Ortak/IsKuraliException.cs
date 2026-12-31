namespace BiletPlatformu.Domain.Ortak;

/// <summary>Bir iş kuralı ihlal edildiğinde fırlatılır. Mesajı kullanıcıya gösterilebilir.</summary>
public class IsKuraliException(string mesaj) : Exception(mesaj);
