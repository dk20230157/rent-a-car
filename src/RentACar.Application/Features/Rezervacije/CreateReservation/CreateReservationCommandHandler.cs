using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Rezervacije.CreateReservation;

public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, int>
{
    private const decimal StudentskiPopust = 0.10m;
    private const int MaksAktivnihRezervacija = 2;

    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _timeProvider;

    public CreateReservationCommandHandler(IUnitOfWork uow, TimeProvider timeProvider)
    {
        _uow = uow;
        _timeProvider = timeProvider;
    }

    public async Task<int> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        var klijent = await _uow.Klijenti.GetByIdAsync(request.KlijentId, cancellationToken)
            ?? throw new NotFoundException("Klijent", request.KlijentId);

        var danas = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
        if (await _uow.Rezervacije.CountAktivneAsync(klijent.Id, danas, cancellationToken) >= MaksAktivnihRezervacija)
        {
            throw new ConflictException(
                $"Klijent može imati najviše {MaksAktivnihRezervacija} aktivne rezervacije istovremeno.");
        }

        var vozilo = await _uow.Vozila.GetByIdAsync(request.VoziloId, cancellationToken)
            ?? throw new NotFoundException("Vozilo", request.VoziloId);

        if (await _uow.Rezervacije.HasOverlapAsync(vozilo.Id, request.DatumOd, request.DatumDo, cancellationToken))
        {
            throw new ConflictException(
                $"Vozilo '{vozilo.Registracija}' je već rezervisano u periodu {request.DatumOd:dd.MM.yyyy}–{request.DatumDo:dd.MM.yyyy}.");
        }

        var stavke = await NapraviStavkeOpremeAsync(request, cancellationToken);

        var brojDana = request.DatumDo.DayNumber - request.DatumOd.DayNumber;
        var opremaPoDanu = stavke.Sum(s => s.Kolicina * s.CenaPoDanu);
        var ukupnaCena = brojDana * (vozilo.DnevnaCena + opremaPoDanu);

        if (klijent.JeStudent)
        {
            ukupnaCena = Math.Round(ukupnaCena * (1 - StudentskiPopust), 2, MidpointRounding.AwayFromZero);
        }

        var rezervacija = new Rezervacija
        {
            KlijentId = request.KlijentId,
            VoziloId = vozilo.Id,
            DatumOd = request.DatumOd,
            DatumDo = request.DatumDo,
            MestoPreuzimanja = request.MestoPreuzimanja.Trim(),
            DatumKreiranja = _timeProvider.GetUtcNow().UtcDateTime,
            UkupnaCena = ukupnaCena,
        };

        foreach (var stavka in stavke)
        {
            rezervacija.Oprema.Add(stavka);
        }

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
                CenaPoDanu = oprema.CenaPoDanu,
            });
        }

        return stavke;
    }
}
