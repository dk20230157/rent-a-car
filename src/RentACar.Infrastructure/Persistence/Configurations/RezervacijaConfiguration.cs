using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Configurations;

public class RezervacijaConfiguration : IEntityTypeConfiguration<Rezervacija>
{
    public void Configure(EntityTypeBuilder<Rezervacija> builder)
    {
        builder.ToTable("Rezervacije");

        builder.Property(r => r.MestoPreuzimanja)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne(r => r.Vozilo)
            .WithMany(v => v.Rezervacije)
            .HasForeignKey(r => r.VoziloId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Klijent)
            .WithMany(k => k.Rezervacije)
            .HasForeignKey(r => r.KlijentId);
    }
}
