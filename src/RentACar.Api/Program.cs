using System.Text.Json.Serialization;
using RentACar.Api.Middleware;
using RentACar.Application;
using RentACar.Infrastructure;
using RentACar.Infrastructure.Persistence.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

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

// Prvi u nizu: hvata izuzetke iz svega što sledi (kontroleri, MediatR, handleri) i vraća 400/404/409/500.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    await DbSeeder.SeedAsync(app.Services);
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
