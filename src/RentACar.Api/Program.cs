using System.Text.Json.Serialization;
using RentACar.Api.Auth;
using RentACar.Api.Middleware;
using RentACar.Application;
using RentACar.Infrastructure;
using RentACar.Infrastructure.Persistence.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddJwtAuthentication();
builder.Services.AddAuthorization();

// ProblemDetails i za odgovore bez tela (401, 403, nepostojeća ruta), isti oblik kao ostale greške.
builder.Services.AddProblemDetails();

builder.Services
    .AddControllers(options =>
    {
        // Pravila za podatke su samo u FluentValidation validatorima (Application).
        // Bez ovoga bi MVC svako non-nullable string polje sam proglasio obaveznim, sa drugačijom porukom.
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options =>
    {
        // Enum (npr. TipVozila) se u JSON-u piše i čita kao tekst: "Automobil", "Kombi".
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Prvi u nizu: hvata izuzetke iz svega što sledi (kontroleri, MediatR, handleri) i vraća 400/401/404/409/500.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Prazni odgovori sa greškom (npr. 401 od JWT-a, 403) dobijaju telo u formatu ProblemDetails.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    await DbSeeder.SeedAsync(app.Services);
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Redosled je bitan: prvo se iz tokena utvrdi ko je korisnik, pa se onda proverava šta sme.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
