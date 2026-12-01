using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Configurations;

public class KlijentConfiguration : IEntityTypeConfiguration<Klijent>
{
    public void Configure(EntityTypeBuilder<Klijent> builder)
    {
        builder.ToTable("Klijenti");

        builder.Property(k => k.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(k => k.ImePrezime)
            .IsRequired()
            .HasMaxLength(100);

        // 1:1 sa Identity korisnikom: Klijent.Id je ujedno strani ključ na AspNetUsers.Id.
        builder.HasOne<IdentityUser>()
            .WithOne()
            .HasForeignKey<Klijent>(k => k.Id);
    }
}
