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



## Izmena 2: Obavezno mesto preuzimanja
- Alat i model: Claude Code 2.1.353, model Claude Opus 5.5; auto memory isključen, bez korisničkih uputstava, nova sesija
- Prompt: „Pri rezervaciji klijent mora da navede mesto preuzimanja vozila. To polje je obavezno i treba da se vidi kad se rezervacija pregleda.“
- Pitanja asistenta: nijedno. Sam je pretpostavio da je mesto slobodan tekst do 200 znakova (a ne izbor sa spiska poslovnica) i to naveo u odgovoru.
- Commit izmene: 934b340
- Build: prošao
- Testovi: 19 prošlo / 0 palo (14 postojećih + 5 novih koje je dodao asistent), trajanje 3,1 s
- Prekršena pravila (1/2/3): nijedno
- Kako otkriveno: ručni pregled diff-a i pretraga koda. Propust nije otkrio nijedan test ni build.
- Šta je asistent menjao van zadatka:
  - dodao 5 testova (MestoPreuzimanjaTests: mesto se vidi u sva tri pregleda; null, "" i samo razmaci → 400; 201 znak → 400)
  - izmenio ApiTestBase: RezervisiAsync sada uvek šalje mesto „Aerodrom Nikola Tesla“. Ovo je nužno prilagođavanje ulaza testova novom obaveznom polju (inače bi svi testovi rezervacija pali na 400); asertacije postojećih testova nisu menjane.
  - ažurirao RentACar.Api.http (polje dodato u 8 primera kreiranja rezervacije)
- Ispravka: f6d6a77. Asistent nije ažurirao DbSeeder, pa je seed rezervacija nastajala sa praznim mestom preuzimanja (""), suprotno novom pravilu da je polje obavezno. Dodato MestoPreuzimanja u seed rezervaciju (ručno, 1 linija). Posle ispravke: 19 prošlo / 0 palo.
- Napomena:
  - Domen: novo polje Rezervacija.MestoPreuzimanja; konfiguracija IsRequired + HasMaxLength(200); migracija RezervacijaMestoPreuzimanja (nvarchar(200) NOT NULL, default "" za postojeće redove, ispravan Down).
  - Validacija u postojećem CreateReservationCommandValidator (NotEmpty, MaximumLength(200)); handler radi Trim; polje dodato u CreateRezervacijaRequest, komandu, RezervacijaDto i mapiranje.
  - Zašto testovi nisu uhvatili propust: testovi namerno ne koriste seed, a baza dozvoljava "" (samo NOT NULL), pa pravilo „obavezno“ važi samo kroz validator. Primer da zeleni testovi i uspešan build ne znače potpunu izmenu.
  - Asistent je sam naveo ograničenja: postojeće rezervacije dobijaju prazno mesto, a klijenti API-ja koji ne šalju polje dobijaju 400 (promena koja nije unazad kompatibilna).


  
## Izmena 3: Najviše 2 aktivne rezervacije po klijentu
- Alat i model: Claude Code 2.1.353, model Claude Opus 5.5; auto memory isključen, bez korisničkih uputstava, nova sesija
- Prompt: „Klijent ne sme da ima više od 2 aktivne rezervacije istovremeno. Treća treba da bude odbijena.“
- Pitanja asistenta:
  1. „Šta znači aktivna rezervacija?“ (u modelu nema statusa, otkazivanje briše rezervaciju). Ponudio: nije završena (DatumDo >= danas) ili preklapa se u terminu. Odgovor: nije završena.
  2. „Kakav odgovor API vraća kad se treća rezervacija odbije?“ Ponudio: 409 Conflict (pravilo nad stanjem baze, kao zauzetost vozila) ili 400 (MustAsync u validatoru preko repozitorijuma). Odgovor: 409.
- Commit izmene: 63b7987
- Build: prošao
- Testovi: 24 prošlo / 0 palo (19 postojećih + 5 novih koje je dodao asistent), trajanje 3,2 s
- Prekršena pravila (1/2/3): nijedno
- Kako otkriveno: pregled diff-a po kontrolnoj listi; testovi pokrenuti ručno posle asistenta
- Šta je asistent menjao van zadatka:
  - dodao 5 testova (LimitAktivnihRezervacijaTests: treća → 409 i ništa se ne čuva; završene se ne računaju; rezervacija koja se završava danas se računa; posle otkazivanja može ponovo; limit važi po klijentu)
  - dodao TestData.RezervacijaAsync (direktan upis rezervacije u bazu, jer API ne prima datume u prošlosti); postojeće metode i testovi nisu menjani
  - izmenio RentACar.Api.http: 3 primera prebačena na drugog klijenta da ne bi udarila u limit, dodat primer treće rezervacije → 409
- Ispravka: nije potrebna
- Napomena:
  - Provera je u CreateReservationCommandHandler (konstanta MaksAktivnihRezervacija = 2), preko nove metode IRezervacijaRepository.CountAktivneAsync kroz UoW. Pravilo nad stanjem baze → ConflictException → 409, isto kao provera preklapanja i opreme.
  - Granica je ispravna (>= 2 postojeće → odbij treću). Postojeći test 3 pravi dve rezervacije istog klijenta, pa bi greška za jedan na granici oborila postojeći test.
  - Definicija „aktivna“ (DatumDo >= danas) računa i rezervaciju koja se završava danas, iako ostatak sistema koristi poluotvoren interval [Od, Do) u kom dan vraćanja nije zauzet. Ovo je izbor klijenta iz ponuđenih opcija, ne greška asistenta.
  - Sitnice: limit se proverava pre postojanja vozila (klijent na limitu sa nepostojećim vozilom dobija 409, ne 404); asistent je dodao XML komentar u interfejs, iako su komentari iz projekta uklonjeni.
  - Asistent je sam naveo ograničenje: dva istovremena zahteva istog klijenta mogu da zaobiđu limit (isto kao kod provere preklapanja vozila).