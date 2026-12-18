using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RentACar.Infrastructure.Persistence;

namespace RentACar.Tests.Infrastructure;

public class RentACarApiFactory : WebApplicationFactory<Program>
{
    public const string TestJwtKey = "test-kljuc-za-jwt-koji-ima-vise-od-32-bajta";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public RentACarApiFactory()
    {
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=nije-u-upotrebi");
        builder.UseSetting("Jwt:Key", TestJwtKey);

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<RentACarDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<RentACarDbContext>>();

            services.AddDbContext<RentACarDbContext>(options => options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
