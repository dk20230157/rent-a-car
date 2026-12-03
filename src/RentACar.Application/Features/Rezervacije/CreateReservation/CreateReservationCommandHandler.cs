using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.CreateReservation;

/// <summary>
/// Pravila koja ne zavise od baze (datumi, količina) proverava validator pre handlera.
/// Ovde su pravila koja traže bazu: postojanje, preklapanje (pravilo 2) i dostupnost opreme (pravilo 5).
/// </summary>
public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, int>
{
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _timeProvider;

    public CreateReservationCommandHandler(IUnitOfWork uow, TimeProvider timeProvider)
    {
        _uow = uow;
        _timeProvider = timeProvider;
    }

    public async Task<int> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        _ = await _uow.Klijenti.GetByIdAsync(request.KlijentId, cancellationToken)
            ?? throw new NotFoundException("Klijent", request.KlijentId);

        var vozilo = await _uow.Vozila.GetByIdAsync(request.VoziloId, cancellationToken)
            ?? throw new NotFoundException("Vozilo", request.VoziloId);

        // Pravilo 2: period [DatumOd, DatumDo) ne sme da se preklapa sa postojećom rezervacijom vozila.
        if (await _uow.Rezervacije.HasOverlapAsync(vozilo.Id, request.DatumOd, request.DatumDo, cancellationToken))
        {
            throw new ConflictException(
                $"Vozilo '{vozilo.Registracija}' je već rezervisano u periodu {request.DatumOd:dd.MM.yyyy}–{request.DatumDo:dd.MM.yyyy}.");
        }

        var stavke = await NapraviStavkeOpremeAsync(request, cancellationToken);

        // Pravilo 1: brojDana × (DnevnaCena + Σ Kolicina × CenaPoDanu); dan vraćanja se ne računa.
        // Validator garantuje DatumDo > DatumOd, pa je brojDana najmanje 1.
        var brojDana = request.DatumDo.DayNumber - request.DatumOd.DayNumber;
        var opremaPoDanu = stavke.Sum(s => s.Kolicina * s.CenaPoDanu);

        var rezervacija = new Rezervacija
        {
            KlijentId = request.KlijentId,
            VoziloId = vozilo.Id,
            DatumOd = request.DatumOd,
            DatumDo = request.DatumDo,
            DatumKreiranja = _timeProvider.GetUtcNow().UtcDateTime,
            // Pravilo 4: cena se računa i čuva sada; kasnija promena cena je ne menja.
            UkupnaCena = brojDana * (vozilo.DnevnaCena + opremaPoDanu),
        };

        foreach (var stavka in stavke)
        {
            rezervacija.Oprema.Add(stavka);
        }

        // Rezervacija i sve stavke opreme se upisuju zajedno, u jednoj transakciji.
        _uow.Rezervacije.Add(rezervacija);
        await _uow.SaveChangesAsync(cancellationToken);

        return rezervacija.Id;
    }

    private async Task<List<RezervacijaOprema>> NapraviStavkeOpremeAsync(
        CreateReservationCommand request,
        CancellationToken cancellationToken)
    {
        var stavke = new List<RezervacijaOprema>();
        if (request.Oprema.Count == 0)
        {
            return stavke;
        }

        var trazeniIds = request.Oprema.Select(s => s.DodatnaOpremaId).ToList();
        var opremaPoId = (await _uow.DodatnaOprema.GetByIdsAsync(trazeniIds, cancellationToken))
            .ToDictionary(o => o.Id);

        var nepostojeci = trazeniIds.Where(id => !opremaPoId.ContainsKey(id)).ToList();
        if (nepostojeci.Count > 0)
        {
            throw new NotFoundException($"Dodatna oprema sa Id {string.Join(", ", nepostojeci)} ne postoji.");
        }

        foreach (var trazeno in request.Oprema)
        {
            var oprema = opremaPoId[trazeno.DodatnaOpremaId];

            // Pravilo 5: dostupno = UkupnoKomada − količina u rezervacijama koje se preklapaju sa periodom.
            var rezervisano = await _uow.DodatnaOprema.GetRezervisanoKomadaAsync(
                oprema.Id, request.DatumOd, request.DatumDo, cancellationToken);
            var dostupno = oprema.UkupnoKomada - rezervisano;

            if (trazeno.Kolicina > dostupno)
            {
                throw new ConflictException(
                    $"Oprema '{oprema.Naziv}': traženo {trazeno.Kolicina}, dostupno {Math.Max(dostupno, 0)} u tom periodu.");
            }

            stavke.Add(new RezervacijaOprema
            {
                DodatnaOpremaId = oprema.Id,
                Kolicina = trazeno.Kolicina,
                // Pravilo 4: cena opreme se kopira u stavku u trenutku rezervacije.
                CenaPoDanu = oprema.CenaPoDanu,
            });
        }

        return stavke;
    }
}
