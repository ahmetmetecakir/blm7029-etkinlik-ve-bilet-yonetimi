namespace BiletPlatformu.Domain.Etkinlikler;

public class Koltuk
{
    public int Id { get; private set; }
    public int EtkinlikId { get; private set; }
    public char Sira { get; private set; }
    public int No { get; private set; }

    public string Kod => $"{Sira}{No}";

    private Koltuk() { }

    internal Koltuk(char sira, int no)
    {
        Sira = sira;
        No = no;
    }
}
