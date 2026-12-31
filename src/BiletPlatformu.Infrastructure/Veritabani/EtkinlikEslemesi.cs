using BiletPlatformu.Domain.Etkinlikler;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BiletPlatformu.Infrastructure.Veritabani;

internal class EtkinlikEslemesi : IEntityTypeConfiguration<Etkinlik>
{
    public void Configure(EntityTypeBuilder<Etkinlik> etkinlik)
    {
        etkinlik.ToTable("Etkinlikler");
        etkinlik.Property(e => e.Ad).HasMaxLength(200);
        etkinlik.Property(e => e.Mekan).HasMaxLength(200);
        etkinlik.HasMany(e => e.Koltuklar).WithOne().HasForeignKey(k => k.EtkinlikId);
        etkinlik.Navigation(e => e.Koltuklar).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal class KoltukEslemesi : IEntityTypeConfiguration<Koltuk>
{
    public void Configure(EntityTypeBuilder<Koltuk> koltuk)
    {
        koltuk.ToTable("Koltuklar");
        koltuk.Ignore(k => k.Kod);
        koltuk.HasIndex(k => new { k.EtkinlikId, k.Sira, k.No }).IsUnique();
    }
}
