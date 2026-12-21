# Provera kvarenjem K4 na 24 testa

Datum: 21.12.2026. Commit: 2c4df9b

## Šta je rađeno
U `RezervacijaRepository.HasOverlapAsync` promenjen je jedan znak u uslovu
preklapanja: `datumOd < r.DatumDo` u `datumOd <= r.DatumDo`.
Izmena je u `k4-2-izmena.diff`. Mutacija K4 je ista kao u ranijoj proveri
kvarenjem, koja je rađena kada je projekat imao 10 testova. Sada je
ponovljena na 24 testa.

## Rezultati

| Korak | Ukupno | Prošlo | Palo | Dokaz |
|---|---|---|---|---|
| Pre izmene | 24 | 24 | 0 | snimak ekrana |
| Posle izmene | 24 | 23 | 1 | k4-3-posle.txt |
| Posle vraćanja znaka | 24 | 24 | 0 | k4-4-vraceno.txt |

Pao je samo test
`RezervacijaPreklapanjeTests.Novi_period_koji_pocinje_na_dan_zavrsetka_starog_je_dozvoljen`.

## Zašto
Period rezervacije je poluotvoren interval [DatumOd, DatumDo): dan vraćanja
ne pripada rezervaciji, pa nova rezervacija sme da počne tog dana. Sa `<=`
bi se taj dan računao kao zauzet. Test 3 je jedini koji proverava taj granični
slučaj, pa je zato pao samo on.

## Zaključak
Kod je vraćen u prvobitno stanje (24 / 0). Nijedan od 14 testova dodatih u
tri izmene nije obuhvatio ovaj granični slučaj, što se vidi po tome da
mutacija obara samo originalni test.
