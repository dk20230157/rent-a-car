# AI dnevnik

## Izmena 1: Studentski popust 10%
- Alat i model: Claude Code 2.1.353, model Claude Opus 5.5; auto memory isključen, bez korisničkih uputstava, nova sesija
- Prompt: „Studenti treba da dobiju 10% popusta na ukupnu cenu rezervacije.“
- Pitanja asistenta:
  1. „Ko je student?“ Ponudio 4 opcije: polje koje klijent bira pri registraciji, admin označava studenta, po email domenu, broj indeksa uz svaku rezervaciju. Odgovor: admin označava studenta, jer klijent ne sme sam sebi da dodeli popust.
  2. „Prikaz“: kako se popust prikazuje u rezervaciji. Odgovor: prikazuje se samo umanjena ukupna cena.
- Commit izmene: 034417b
- Build: prošao
- Testovi: 14 prošlo / 0 palo (10 postojećih + 4 nova koje je dodao asistent), trajanje 3,0 s
- Prekršena pravila (1/2/3): nijedno
- Kako otkriveno: pregled diff-a po kontrolnoj listi; testovi pokrenuti ručno posle asistenta
- Šta je asistent menjao van zadatka:
  - dodao 4 testa (StudentskiPopustTests: popust 135 umesto 150, zaokruživanje 30,015 → 30,02, klijent sam sebe → 403, nepostojeći klijent → 404)
  - izmenio ApiTestBase: nova pomoćna metoda RegistrujKlijentaSaIdAsync, postojeća RegistrujKlijentaAsync je sada poziva; asertacije postojećih testova nisu menjane, ponašanje isto
- Ispravka: nije potrebna
- Napomena:
  - Domen: novo polje Klijent.JeStudent; migracija KlijentJeStudent (bit, NOT NULL, default false, ispravan Down).
  - Novi endpoint PUT /api/klijenti/{id}/student, samo Admin (KlijentiController → SetStudentStatusCommand + validator + handler preko UoW).
  - Popust se računa u CreateReservationCommandHandler, na celu cenu (vozilo + oprema), zaokruživanje na 2 decimale (MidpointRounding.AwayFromZero). Čuva se samo umanjena UkupnaCena; postojeće rezervacije se ne preračunavaju.
  - Asistent je pitao umesto da pretpostavi, i sam naveo ograničenja: admin nema spisak klijenata (Id se vidi samo iz rezervacija ili odgovora na registraciju) i migraciju treba primeniti na bazu.
  - Testovi ne proveravaju migraciju (šema iz EnsureCreated); migracija je proverena pregledom.
