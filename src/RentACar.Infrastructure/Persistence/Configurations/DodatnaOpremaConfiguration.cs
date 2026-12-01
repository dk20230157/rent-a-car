using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Configurations;

public class DodatnaOpremaConfiguration : IEntityTypeConfiguration<DodatnaOprema>
{
    public void Configure(EntityTypeBuilder<DodatnaOprema> builder)
    {
        builder.ToTable("DodatnaOprema");

        builder.Property(o => o.Naziv)
            .IsRequired()
            .HasMaxLength(100);
    }
}
