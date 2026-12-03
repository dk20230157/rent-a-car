using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Configurations;

public class RezervacijaOpremaConfiguration : IEntityTypeConfiguration<RezervacijaOprema>
{
    public void Configure(EntityTypeBuilder<RezervacijaOprema> builder)
    {
        builder.ToTable("RezervacijeOprema");

        builder.HasKey(ro => new { ro.RezervacijaId, ro.DodatnaOpremaId });

        builder.HasOne(ro => ro.Rezervacija)
            .WithMany(r => r.Oprema)
            .HasForeignKey(ro => ro.RezervacijaId);

        builder.HasOne(ro => ro.DodatnaOprema)
            .WithMany(o => o.Rezervacije)
            .HasForeignKey(ro => ro.DodatnaOpremaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
