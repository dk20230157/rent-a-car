using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence;

public class RentACarDbContext : IdentityDbContext<IdentityUser>
{
    public RentACarDbContext(DbContextOptions<RentACarDbContext> options)
        : base(options)
    {
    }

    public DbSet<KategorijaVozila> KategorijeVozila => Set<KategorijaVozila>();
    public DbSet<Vozilo> Vozila => Set<Vozilo>();
    public DbSet<Automobil> Automobili => Set<Automobil>();
    public DbSet<Kombi> Kombiji => Set<Kombi>();
    public DbSet<Klijent> Klijenti => Set<Klijent>();
    public DbSet<Rezervacija> Rezervacije => Set<Rezervacija>();
    public DbSet<DodatnaOprema> DodatnaOprema => Set<DodatnaOprema>();
    public DbSet<RezervacijaOprema> RezervacijeOprema => Set<RezervacijaOprema>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(RentACarDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Svi novčani iznosi u modelu su decimal(10,2).
        configurationBuilder.Properties<decimal>().HavePrecision(10, 2);
    }
}
