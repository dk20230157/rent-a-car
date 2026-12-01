using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Configurations;

public class VoziloConfiguration : IEntityTypeConfiguration<Vozilo>
{
    public void Configure(EntityTypeBuilder<Vozilo> builder)
    {
        builder.ToTable("Vozila");

        // TPH: Automobil i Kombi su u istoj tabeli, razlikuju se po koloni TipVozila.
        builder.HasDiscriminator<string>("TipVozila")
            .HasValue<Automobil>(nameof(Automobil))
            .HasValue<Kombi>(nameof(Kombi));

        builder.Property("TipVozila")
            .HasMaxLength(20);

        builder.Property(v => v.Marka)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(v => v.Model)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(v => v.Registracija)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(v => v.Registracija)
            .IsUnique();

        builder.HasOne(v => v.KategorijaVozila)
            .WithMany(k => k.Vozila)
            .HasForeignKey(v => v.KategorijaVozilaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
