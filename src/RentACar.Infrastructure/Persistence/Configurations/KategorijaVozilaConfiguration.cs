using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Configurations;

public class KategorijaVozilaConfiguration : IEntityTypeConfiguration<KategorijaVozila>
{
    public void Configure(EntityTypeBuilder<KategorijaVozila> builder)
    {
        builder.ToTable("KategorijeVozila");

        builder.Property(k => k.Naziv)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(k => k.Naziv)
            .IsUnique();
    }
}
