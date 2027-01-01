# Market – starter projekat za seminarski rad (RS1 2026/27)

Starter je kompletna aplikacija na kojoj radite seminarski rad:

| Folder | Sadržaj |
|---|---|
| [`Market.Backend/`](Market.Backend/) | ASP.NET Core Web API, .NET 10, Clean Architecture, CQRS (MediatR), FluentValidation, EF Core (SQL Server), JWT + refresh tokeni |
| [`Market.Frontend/`](Market.Frontend/) | Angular 21 (NgModules), Angular Material, ngx-translate (bosanski/engleski) |

Starter sadrži i gotove primjere (korpa, checkout, narudžbe kupca, promocije, upload slike, konvertor valuta…). Ono što vašoj temi ne treba – obrišite. Kod iz startera se ne boduje; boduje se ono što sami napravite.

## Preduslovi

- .NET 10 SDK (10.0.100 ili noviji; verzija je zadana u `Market.Backend/global.json`)
- Visual Studio 2026 (v18) ili noviji, Rider 2025.3+ ili VS Code sa C# Dev Kit. Visual Studio 2022 ne može buildati .NET 10.
- Node.js `^20.19`, `^22.12` ili `>= 24` (zahtjev Angulara 21; preporuka: 22 ili 24 LTS)
- SQL Server na `localhost,1433`, korisnik `sa`, lozinka `test` (connection string je u `Market.Backend/Market.API/appsettings.json`)
- Repozitorij klonirajte u kratak folder (npr. `C:\rs1`) i jednom uključite duge putanje: `git config --global core.longpaths true`

## Pokretanje backenda

Jednom na računaru (HTTPS certifikat za localhost):

```bash
dotnet dev-certs https --trust
```

Pokretanje iz foldera `starter/Market.Backend`:

```bash
dotnet run --project Market.API --launch-profile https
```

U Visual Studiju: startup projekat `Market.API`, profil `https` (prvi u listi).

- API: `https://localhost:7100` (i `http://localhost:5100`, koji preusmjerava na https)
- Swagger: `https://localhost:7100/swagger`
- Baza `Market2026` se pri pokretanju sama kreira i migrira, a demo podaci se upisuju u okruženjima `Development` i `Testing`.
- Profil `https-testing` pokreće okruženje `Testing` (vidi „Okruženja”).

## Pokretanje frontenda

Iz foldera `starter/Market.Frontend`:

```bash
npm ci
npm start
```

Aplikacija: `http://localhost:4200`. Backend mora biti pokrenut.

Ako HTTPS certifikat ne radi, pokrenite backend s profilom `http` i u `src/environments/environment.development.ts` stavite `apiUrl: 'http://localhost:5100'`.

## Testni nalozi i demo podaci

| Uloga | Email | Lozinka | Ime |
|---|---|---|---|
| Administrator | `admin@market.local` | `Admin123!` | Admin Market |
| Doktor | `doctor1@eapoteka.local` | `Doctor123!` | Amra Hodžić |
| Doktor | `doctor2@eapoteka.local` | `Doctor123!` | Emir Begović |
| Farmaceut | `pharmacist1@eapoteka.local` | `Pharmacist123!` | Lejla Mehmedović |
| Farmaceut | `pharmacist2@eapoteka.local` | `Pharmacist123!` | Tarik Softić |
| Pacijent | `patient1@eapoteka.local` | `Patient123!` | Selma Kovačević |
| Pacijent | `patient2@eapoteka.local` | `Patient123!` | Haris Delić |
| Pacijent | `patient3@eapoteka.local` | `Patient123!` | Merima Husić |
| Farmaceut (Swagger) | `string` | `string` | |
| Farmaceut (testovi) | `test` | `test123` | |

Administrator nakon prijave ide na `/admin`, doktor na `/doctor`, farmaceut na `/pharmacist`, a pacijent na `/client`. Samostalna registracija na `/auth/register` pravi **pacijenta** (odmah je prijavljen). Lozinka mora imati najmanje 8 znakova, bar jedno slovo i jednu cifru.

Pri pokretanju u okruženju **Development** ili **Testing** `DynamicDataSeeder` (`Market.Infrastructure/Database/Seeders`) ubacuje i:

- **97 lijekova** u 4 grupe (kardiovaskularni, antidijabetici, astma/KOPB, antibiotici), podaci u `MedicineSeedData.cs`. 85 ih je s Pozitivne A liste lijekova Kantona Sarajevo (ATC, proizvođač, pakovanje, cijena koju priznaje Zavod), a 12 nije na listi (stvarni preparati, približne cijene). Na A listi je participacija 0 KM, ali 10 lijekova (npr. Glucophage, Concor, Januvia) ima **izmišljenu** participaciju veću od 0, da se na demo podacima vidi obračun cijene.
- **10 pacijenata** s ispravnim JMBG-om, raspoređenih na dva doktora; Selma, Haris i Merima su povezani s nalozima `patient1..3`.
- **14 nalaza specijalista** (MKB-10 šifre: hipertenzija, dijabetes, astma, KOPB, infekcije) koji odgovaraju seed lijekovima.
- **188 serija na lageru**, s namjernim slučajevima za kasnije funkcionalnosti: dvije serije različitog roka (Concor, FEFO), serija koja ističe za manje od 30 dana (Amoxibos), istekla serija (Duoclav), zaliha ispod minimuma (Lantus) i lijekovi bez serije (Spiriva, Tresiba).
- **6 zahtjeva za terapiju** za naloge `patient1..3`: na čekanju, prihvaćeni i odbijeni s razlogom. Selma (`patient1`) ima sva tri statusa.
- **1 terapija** (Selma, Glucophage 1-0-1, 90 dana), propisana iz njenog prihvaćenog zahtjeva. Harisov prihvaćen zahtjev (Amlopin) je bez terapije, pa se na njemu može isprobati propisivanje.
- **3 obavijesti** za Selmu: jedna pročitana (prihvaćen zahtjev) i dvije nepročitane (odbijen zahtjev, propisana terapija). Obavijesti farmaceutima o lageru pravi dnevna provjera čim se aplikacija pokrene (4 po farmaceutu).

Datumi (nalazi, rokovi serija, terapije) su relativni u odnosu na dan pokretanja, pa podaci ne zastarijevaju. Seeder ne radi u Production (nalozi s poznatim lozinkama).

Korisnici, pacijenti, nalazi, serije, zahtjevi, terapije i obavijesti se seed-aju samo ako je odgovarajuća tabela prazna, a lijekovi se dodaju po nazivu (ručno uneseni lijekovi ostaju). Za potpuno svježe demo podatke obrišite bazu i ponovo pokrenite backend:

```bash
cd Market.Backend
dotnet ef database drop --project Market.Infrastructure --startup-project Market.API
dotnet run --project Market.API
```

## Funkcionalnosti eApoteke

| Funkcionalnost | Ruta (frontend) | API | Ko |
|---|---|---|---|
| Šifarnik lijekova (pretraga, sortiranje, paging, dodavanje, izmjena, brisanje) | `/admin/medicines` | `/Medicines` | administrator |
| Upravljanje korisnicima | `/admin/users` | `/Users` | administrator |
| Podaci o apoteci i postavke | `/admin/settings` | `/Pharmacy`, `/Settings` | administrator (`GET /Pharmacy` je javan) |
| Pacijenti doktora (pretraga, sortiranje, paging, dodavanje, izmjena, provjera JMBG-a) | `/doctor/patients` | `/Patients` | doktor |
| Nalazi specijalista (karton pacijenta, lista s pagingom, novi nalaz) | `/doctor/patients/:id` | `/Patients/{patientId}/Findings` | doktor |
| Stanje lagera po lijeku (ukupno, minimum, najbliži rok, oznake) | `/pharmacist/stock` | `/Stock/medicines` | farmaceut |
| Serije lijekova (filter po lijeku i roku, paging, nova serija) | `/pharmacist/batches` | `/Stock/batches` | farmaceut |
| Zahtjevi za terapiju (vlastiti zahtjevi, filter po statusu, paging, novi zahtjev) | `/client/therapy-requests` | `/TherapyRequests/my`, `POST /TherapyRequests` | pacijent |
| Obrada zahtjeva (lista, filter po statusu, paging, detalji s nalazima, prihvati / odbij) | `/doctor/therapy-requests` | `/TherapyRequests` | doktor |
| Propisivanje terapije (wizard u 5 koraka) | `/doctor/therapies/new` | `POST /Therapies` | doktor |
| Terapije pacijenta (kartica u kartonu, paging) | `/doctor/patients/:id` | `/Patients/{patientId}/Therapies` | doktor |
| Moje terapije (kartice, paging, QR kod) | `/client/therapies` | `/Therapies/my` | pacijent |
| PDF terapije (preuzimanje) | `/client/therapies`, `/doctor/patients/:id` | `/Therapies/{id}/pdf` | pacijent, doktor |
| Pronalazak pacijenta u apoteci (JMBG, skener ili QR kod) | `/pharmacist/dispensing` | `POST /Therapies/lookup` | farmaceut |
| Izdavanje lijekova (po terapiji i van liste, umanjenje lagera po FEFO, obračun cijene, naplata u KM ili EUR) | `/pharmacist/dispensing` | `POST /Dispensings` | farmaceut |
| Dosadašnja izdavanja pacijenta i storno (povrat na lager i povrat novca) | `/pharmacist/dispensing` | `GET /Dispensings`, `PUT /Dispensings/{id}/cancel` | farmaceut |
| Obavijesti (broj nepročitanih, lista, filter, paging, označavanje kao pročitano) | `/client/notifications`, `/pharmacist/notifications` | `/Notifications` | pacijent, farmaceut (API: svaki prijavljeni) |
| Dnevna provjera zaliha i rokova (pozadinski proces) | `/pharmacist/notifications` (rezultat) | `GET /Notifications` (rezultat) | farmaceut |
| Stanje dnevne provjere (posljednje i sljedeće pokretanje, historija s filterom i pagingom, ručno pokretanje) | `/admin/background-jobs` | `/BackgroundJobs` | admin |
| Izbor lijeka u formama (samo naziv i oblik) | – | `GET /Medicines/lookup` | svaki prijavljeni |

### Upravljanje korisnicima

- Lista korisnika s pretragom (ime, prezime, email), filterom po ulozi i statusu, sortiranjem i pagingom.
- Administrator dodaje doktore, farmaceute, pacijente i druge administratore. Svaki korisnik ima **jednu ulogu**, a administrator mu pri kreiranju postavlja početnu lozinku (ista pravila kao kod registracije).
- Izmjena podataka i uloge, bez promjene lozinke. Promjena uloge odjavljuje korisnika sa svih uređaja, jer je uloga zapisana u tokenu.
- Korisnici se **ne brišu**, jer bi se izgubila historija (pacijenti doktora, kasnije izdavanja). Umjesto toga se **ukida pristup**: korisnik je odmah odjavljen i ne može se prijaviti, a pristup se može vratiti.
- Zaštite (409): administrator ne može sebi ukinuti pristup ni promijeniti ulogu, doktoru koji ima pacijente ne može se promijeniti uloga, a email mora biti jedinstven.

### Podaci o apoteci i postavke

- Postoji **jedna apoteka** i **jedan red postavki** (Id = 1). Nema dodavanja ni brisanja, samo čitanje i izmjena (`GET`/`PUT /Pharmacy` i `GET`/`PUT /Settings`, bez id-a).
- Početne vrijednosti dolaze iz **migracije** (`StaticDataSeeder`, `HasData`), pa postoje u svakom okruženju, i u produkciji.
- **Podaci o apoteci** (naziv, adresa, grad, telefon, email, radno vrijeme) su javni: prikazuju se na početnoj stranici i na PDF dokumentima. Mijenja ih samo administrator.
- **Postavke** (samo administrator):
  - *Upozorenje prije isteka roka (dana)*, 1..365, početno 30: koliko dana prije isteka roka [dnevna provjera](#dnevna-provjera-zaliha-i-rokova) upozorava na seriju lijeka. Isti broj dana koristi i oznaka „Ističe uskoro” na lageru.
  - *Podrazumijevana minimalna zaliha*, 0..10000, početno 10: automatski se upisuje u formu za **novi** lijek. Minimalna zaliha je i dalje **po lijeku** (`Medicine.MinStockLevel`) i dnevna provjera poredi s njom.
- Postavke su u bazi, a ne u `appsettings.json`, da ih administrator može mijenjati kroz aplikaciju bez novog deploya.

### Pacijenti doktora

- Doktor ima svoj dio aplikacije (`/doctor`, meni s lijeve strane). Lista pacijenata ima pretragu (ime, prezime, JMBG, grad), sortiranje i paging.
- Doktor vidi i mijenja **samo svoje** pacijente. Filter radi backend, ne frontend, jer bi inače tuđi podaci ipak stigli u browser.
- Za tuđeg pacijenta (`GET`/`PUT /Patients/{id}`) API vraća **404**, isto kao za nepostojećeg, a ne 403. Tako se pogađanjem id-eva ne može saznati koji pacijenti postoje.
- `DoctorId` se ne šalje u zahtjevu: backend ga uzima iz tokena prijavljenog doktora, pa doktor ne može dodati pacijenta drugom doktoru.
- **Pravila JMBG-a** (`DDMMGGG RR BBB K`):
  - tačno 13 cifara;
  - prvih 7 cifara je stvaran datum koji nije u budućnosti (`GGG` 900–999 → 1900–1999, 000–899 → 2000–2899);
  - kontrolna cifra: `sum = 7(a1+a7) + 6(a2+a8) + 5(a3+a9) + 4(a4+a10) + 3(a5+a11) + 2(a6+a12)`, `k = 11 − sum % 11`; `k = 11` → 0, a za `k = 10` JMBG nije ispravan;
  - datum rođenja mora odgovarati JMBG-u. Forma ga sama popuni iz JMBG-a (može se i ručno mijenjati, a backend provjerava).
- Pravila su na backendu na **jednom mjestu**, u `Market.Domain/Entities/Patients/Jmbg.cs`. Koriste ih validatori za dodavanje i izmjenu i seeder, a pokrivaju ih unit testovi. Frontend validator (`AppValidators.jmbg`) radi isto, ali služi samo da korisnik grešku vidi odmah. Zaštita je backend.
- JMBG je **jedinstven u cijeloj bazi** (409 „Pacijent s ovim JMBG-om već postoji.“, bez imena i doktora zbog privatnosti). Forma upozorava već pri unosu: nakon kratke pauze u kucanju pita `GET /Patients/jmbg-available?jmbg=...&excludeId=...`, koji vraća samo `{ available: true/false }`. Server JMBG ponovo provjerava i pri snimanju.
- Pacijent se **ne briše**: kasnije ima nalaze, terapije i izdavanja lijekova, koji se ne smiju izgubiti.
- Seed: `doctor1` i `doctor2` imaju po 5 pacijenata.

### Nalazi specijalista

- **Karton pacijenta** (`/doctor/patients/:id`, ikona u listi pacijenata) prikazuje podatke pacijenta i njegove nalaze, od najnovijeg, s pagingom. Dugme „Dodaj nalaz” vodi na formu `/doctor/patients/:id/findings/new`.
- Rute su **ugniježđene pod pacijenta**, jer nalaz uvijek pripada pacijentu: `GET` i `POST /Patients/{patientId}/Findings`. `patientId` se uzima iz rute, ne iz tijela zahtjeva.
- Doktor vidi i dodaje nalaze **samo svojim** pacijentima. Tuđi ili nepostojeći pacijent → **404** (isto kao kod pacijenata). Pacijent bez nalaza → 200 i prazna lista.
- Polja nalaza (sva obavezna):
  - *datum*: ne smije biti u budućnosti ni prije datuma rođenja pacijenta;
  - *oblast* (npr. Kardiologija) i *specijalista* (npr. dr. Edin Mehić), do 100 znakova;
  - *šifra dijagnoze* u **MKB-10** formatu: slovo + 2 cifre, opciono tačka + 1–2 cifre (`I10`, `E11.9`, `J45.0`). Čuva se velikim slovima;
  - *opis dijagnoze* (do 200 znakova) i *nalaz i preporuka* (do 2000 znakova).
- „Datum nije u budućnosti” provjerava validator. „Datum nije prije rođenja” treba datum rođenja iz baze, pa ga provjerava handler, koji grešku vraća kao 400 na polju `findingDate`, da je forma prikaže ispod datuma. Datepicker na formi ionako ne nudi nemoguće datume, ali zaštita je backend.
- Nalaz se **ne mijenja i ne briše**: to je medicinski zapis, a kasnije se terapija poziva na nalaz.
- Seed: 14 nalaza sa stvarnim MKB-10 šiframa, datumi su relativni (npr. danas − 40 dana).

### Lager po serijama

- Farmaceut ima svoj dio aplikacije (`/pharmacist`, meni s lijeve strane). Lager vidi **samo farmaceut** (doktor i administrator → 403).
- **Stanje lagera** (`/pharmacist/stock`) prikazuje sve lijekove, i one bez ijedne serije (ukupno 0). Ima pretragu (naziv, ATC), filter „Samo ispod minimuma”, sortiranje i paging.
- **Ukupna količina računa samo neistekle serije**, jer se istekla serija ne smije izdati. Istekla količina je prikazana odvojeno, pa „Ispod minimuma” stvarno znači da lijek treba naručiti.
- Oznake računa backend, frontend ih samo boji:
  - *Ispod minimuma*: ukupno je manje od `Medicine.MinStockLevel`.
  - *Ističe uskoro*: rok je od danas do danas + `ExpiryWarningDays` (postavke). Serija kojoj rok ističe danas još nije istekla.
  - *Isteklo*: rok je prije današnjeg dana.
- **Serije** (`/pharmacist/batches`): filter po lijeku, po roku (svi / ističe uskoro / isteklo) i „Samo dostupne”. Najraniji rok je prvi (FEFO). Lijek je u adresi (`?medicineId=`), pa filter ostaje poslije osvježavanja stranice, a ikona u stanju lagera otvara serije tog lijeka.
- **Nova serija** (`/pharmacist/batches/new`): lijek se bira iz liste prijedloga (autocomplete, pretraga na serveru), rok mora biti u budućnosti, a količina 1..100000. Broj serije se čuva bez razmaka na krajevima i velikim slovima.
- Broj serije je **jedinstven po lijeku**: ista serija istog lijeka → 409, a ista oznaka za drugi lijek je dozvoljena.
- Serija se zasad ne mijenja ručno i ne briše. Dostupnu količinu umanjuje samo izdavanje.

### Zahtjev za terapiju

- Pacijent bira lijek koji već koristi, dopiše poruku (obavezna, do 1000 znakova) i šalje zahtjev **svom doktoru**. Doktor ga zatim prihvati ili odbije.
- Statusi: `Pending` (na ekranu „Poslan”), `Approved` („Prihvaćen”) i `Rejected` („Odbijen”). U bazi su brojevi, a u API-ju tekst.
- **Moji zahtjevi** (`GET /TherapyRequests/my`): pacijent vidi **samo svoje** zahtjeve, od najnovijeg, s filterom po statusu i pagingom. Ostale uloge → 403.
- **Novi zahtjev** (`POST /TherapyRequests`) prima samo `medicineId` i `note`. Pacijenta i doktora backend nalazi preko tokena (korisnik → karton → doktor), pa pacijent ne može poslati zahtjev u tuđe ime.
- Doktor se pamti **na zahtjevu**, iako ga pacijent već ima u kartonu: ako pacijent kasnije promijeni doktora, stari zahtjevi i dalje pokazuju kome su poslani.
- Za isti lijek može postojati samo **jedan zahtjev na čekanju** (409). Kad je obrađen, može se poslati novi.
- Kod odbijenog zahtjeva se vidi razlog i dugme „Pošalji novi”, koje otvara formu s već odabranim lijekom (`?medicineId=`). Stari zahtjev ostaje u listi.
- Korisnik koji se sam registrovao, a doktor ga još nije unio kao pacijenta, nema karton: lista mu je prazna, a slanje vraća 409 s porukom da se obrati doktoru.
- `GET /Medicines/lookup` služi za izbor lijeka i vraća samo id, naziv i oblik, bez cijena. Ostatak `/Medicines` je i dalje samo za administratora.
- Pacijent zahtjev ne može mijenjati ni brisati.

**Obrada (doktor)**

- Doktor vidi i obrađuje **samo zahtjeve poslane njemu** (`DoctorId` iz tokena). Tuđi i nepostojeći zahtjev vraćaju isti 404, a ostale uloge dobiju 403.
- **Lista** (`GET /TherapyRequests`): najnoviji prvi, filter po statusu i paging. Stranica se otvara s filterom „Poslan”.
- **Detalji** (`GET /TherapyRequests/{id}`): zahtjev, pacijent i njegovi nalazi specijalista (postojeći `GET /Patients/{patientId}/Findings`).
- **Prihvati** (`PUT /TherapyRequests/{id}/approve`) samo mijenja status, uz potvrdu u dijalogu.
- **Odbij** (`PUT /TherapyRequests/{id}/reject`) traži razlog (obavezan, do 1000 znakova, provjera i na frontendu i na backendu). Pacijent ga vidi u „Moji zahtjevi”.
- Obraditi se može samo zahtjev na čekanju. Već obrađen vraća 409, a odluka se ne može poništiti.
- Na prihvaćenom zahtjevu je dugme „Propiši terapiju”. Kad je terapija propisana, umjesto dugmeta stoji oznaka.

### Propisivanje terapije

- **Wizard** (`/doctor/therapies/new`): pacijent → dijagnoza → lijekovi i doziranje → trajanje → pregled i potvrda. Na sljedeći korak se može tek kad je trenutni ispravan.
- Otvara se iz kartona (`?patientId=`, pacijent je odabran) ili iz prihvaćenog zahtjeva (`?requestId=`, pacijent je zaključan, a lijek iz zahtjeva već odabran).
- **Dijagnoza** (šifra i opis) je obavezna. Može se preuzeti iz nalaza pacijenta ili upisati ručno.
- **Lijekovi**: 1 do 10, isti lijek ne može dva puta. Uz svaki ide doziranje i opciona napomena (do 500 znakova).
- **Doziranje** je „ujutro-podne-naveče”, npr. `1-0-1`: tačno tri broja 0–9, bar jedan veći od 0. Pravilo je na backendu u klasi `Dosage` (Domain), a na frontendu u `AppValidators`.
- **Inzulin se dozira u jedinicama**, npr. `12-0-20` (0–99 po uzimanju). To važi za lijek kojem je u šifarniku upisano „Jedinica u jednom penu” (`UnitsPerPiece`); ostali lijekovi se doziraju u komadima.
- **Trajanje** je jedno za cijelu terapiju, 1 do 90 dana, a početak je danas ili kasnije. Zadnji dan se ne snima nego računa (početak + broj dana − 1), pa se ne može razići s trajanjem. Isto važi za „aktivna”: danas je između početka i zadnjeg dana.
- `POST /Therapies` snima terapiju i sve stavke odjednom. Doktor se uzima iz tokena. Tuđi ili nepostojeći pacijent, nalaz, lijek ili zahtjev → **404**; zahtjev koji nije prihvaćen ili već ima terapiju → **409**.
- Iz jednog zahtjeva ide najviše jedna terapija, što čuva i jedinstveni indeks u bazi.
- Terapija se **ne mijenja i ne briše** (medicinski zapis, kao nalaz).
- Zasad nije podržano doziranje u mililitrima (sirup) i miligramima (Victoza), ni pola tablete.

**Broj kutija** (`BoxCalculator`, Application sloj)

- Tablete: dnevna doza × broj dana ÷ komada u kutiji, zaokruženo naviše. Primjer: `1-0-1` × 90 dana ÷ 30 = **6 kutija**.
- Inzulin: prvo se iz jedinica izračuna broj penova, pa iz penova broj kutija, oba puta naviše. Primjer: `10-0-10` × 30 dana = 600 j. = 2 pena, a kutija ima 5 penova → **1 kutija**. Kutija se ne otvara, pa se uvijek izdaje cijela.
- Računa se na serveru i snima uz stavku (`BoxesNeeded`), pa kasnija izmjena pakovanja u šifarniku ne mijenja već propisanu terapiju.
- Pojednostavljenje: ne računaju se jedinice za provjeru pena prije uboda ni rok upotrebe otvorenog pena.

### Moje terapije i QR kod

- **Moje terapije** (`/client/therapies`, `GET /Therapies/my`): pacijent vidi **samo svoje** terapije, od najnovije, s pagingom: status, period, doktor, lijekovi, doziranje i preostale kutije. Pacijent se uzima iz tokena, ostale uloge → 403, a nalog bez kartona dobija praznu listu.
- **Preostale kutije** (`BoxesRemaining`) su one koje pacijent još može podići do kraja terapije. Uz njih piše koliko može podići danas (`BoxesAllowedNow`) ili od kojeg datuma (`NextPickupDate`). Pravila su u [Izdavanje i FEFO](#izdavanje-i-fefo).
- **QR kod** pacijent pokazuje u apoteci (dugme „Prikaži QR”). Ima ga aktivna terapija i ona koja još nije počela, a završena ne.
- U QR kodu je samo **slučajan kod** (`Therapy.QrCode`, GUID), koji server dodijeli pri propisivanju. Nije Id, jer se on može pogađati, a nema ni JMBG-a ni dijagnoze, jer QR može pročitati svako ko ga vidi.
- Kod je jedinstven i u bazi (indeks). Migracija postojećim terapijama prvo upiše različite kodove, pa tek onda napravi indeks.
- Backend šalje samo tekst koda, a sliku crta frontend (`angularx-qrcode`; verzija 21 zbog Angulara 21).

### PDF terapije

- Dugme **„Preuzmi PDF”** je na svakoj terapiji, i završenoj: pacijentu na „Moje terapije”, doktoru u kartonu pacijenta.
- U PDF-u su podaci apoteke, pacijent, doktor, dijagnoza, trajanje i lijekovi (oblik, doziranje, broj kutija, upute). **JMBG-a nema**, jer se PDF lako proslijedi dalje. Dokument je uvijek na bosanskom.
- `GET /Therapies/{id}/pdf` traži samo prijavu, a pristup provjerava handler: terapiju dobiju **pacijentov doktor i sam pacijent**, a svi ostali **404**, kao da ne postoji.
- Lijek koji je u međuvremenu obrisan iz šifarnika ostaje u PDF-u.
- PDF se pravi pri svakom pozivu i nigdje se ne snima. Handler skupi podatke, a crta ih `TherapyPdfGenerator` (`Market.Infrastructure/Pdf`) iza interfejsa `ITherapyPdfGenerator`.
- Biblioteka je **QuestPDF** s licencom Community: besplatna je za učenje i za prihod ispod 1M USD godišnje ([uslovi](https://www.questpdf.com/license/guide.html)). Za komercijalnu upotrebu provjerite uslove.
- Frontend fajl traži kroz `HttpClient` (`responseType: 'blob'`), jer običan link ne šalje token.

### Pronalazak pacijenta u apoteci

- Stranica **„Izdavanje”** (`/pharmacist/dispensing`): farmaceut upiše ili skenira kod i vidi pacijenta, njegove terapije, doziranje i preostale kutije. Na istoj stranici se lijekovi i izdaju ([Izdavanje i FEFO](#izdavanje-i-fefo)).
- **Jedno polje prima dvije vrste koda**: JMBG ili QR kod terapije (GUID).
  - *JMBG* → aktivne terapije i one koje još nisu počele, bez završenih. Pacijent bez takvih terapija → 200 i prazna lista.
  - *QR kod* → samo ta terapija. Prikaže se i završena, sa statusom „Završena”, da farmaceut vidi razlog.
- **Ručni skener** radi kao tastatura: upiše kod u polje i pošalje Enter, pa ne treba poseban kod. Barkod mora sadržavati JMBG. Poslije pretrage polje opet ima fokus i označen tekst, pa sljedeće skeniranje zamijeni stari kod.
- Skeniranje kamerom nije podržano.
- `POST /Therapies/lookup` je POST iako samo čita: JMBG bi u adresi završio u logovima, a tijelo zahtjeva se ne loguje. Zato ga nema ni u poruci greške.
- Neispravan kod → **400**, nepoznat → **404**, ostale uloge → **403**.
- Farmaceut **ne vidi dijagnozu**, a u odgovoru nema ni JMBG-a ni QR koda.
- Lijek koji je u međuvremenu obrisan iz šifarnika ostaje u terapiji.

### Izdavanje i FEFO

- Farmaceut na stranici „Izdavanje” upiše broj kutija uz lijek i potvrdi (`POST /Dispensings`). Ostale uloge → **403**. Farmaceut se uzima iz tokena.
- **Lijek s liste** se izdaje samo po **aktivnoj terapiji**. **Lijek van liste** se izdaje bez terapije, ali samo uz potvrdu „Recept je priložen”, koju provjerava i server. Lijekovi bez recepta nisu podržani.
- Jedno izdavanje ima lijekove iz najviše jedne terapije, a uz njih mogu ići i lijekovi van liste.
- **Skener ne može pokrenuti izdavanje**: Enter u formi ne radi ništa, a u prozoru za potvrdu je fokus na „Otkaži”.

**Koliko kutija se smije podići** (`PickupSchedule`, Application sloj)

- Terapija se dijeli na mjesece od po 30 dana, računajući od početka terapije. Podiže se samo za **tekući mjesec**, ne ranije.
- **Svaki propušteni mjesec propada**, čim počne sljedeći. Primjer za terapiju od 90 dana, kad pacijent dođe prvi put:
  - *1–30. dan*: dobija kutije za prvi mjesec.
  - *31–60. dan*: prvi mjesec je propao, dobija samo za drugi.
  - *61–90. dan*: propala su prva dva, dobija samo za treći.
- Od potrebne količine se oduzima ono što je ostalo iz ranijih kutija. Primjer: `1-0-0` × 90 dana, kutija od 28 tableta → 2, pa 1, pa 1 kutija.
- Ukupno se nikad ne izda više od propisanog (`BoxesNeeded`).

**Iz koje serije** (`FefoAllocator`, Application sloj)

- **FEFO** (First Expired, First Out): prvo ide serija kojoj najprije ističe rok, a ako nije dovoljna, ostatak ide iz sljedeće. Serija kojoj rok ističe danas se još izdaje, istekla ne.
- Svaka serija je posebna stavka (`DispensingItem`), pa se uvijek zna iz koje serije je šta izdato.
- **Sve ili ništa**: ako jednog lijeka nema dovoljno, ne izdaje se ništa (**409** s nazivom lijeka). Djelimično izdavanje bira farmaceut tako što upiše manji broj, a lager nikad ne ide u minus.
- Izdavanje i umanjenje lagera su u jednom `SaveChanges`, dakle u jednoj transakciji.
- **Dva farmaceuta u isto vrijeme**: serija ima `RowVersion`. Ko drugi snimi istu seriju dobija **409** i osvježi podatke, pa se ista kutija ne može izdati dvaput.

**Koliko pacijent plaća** (`PriceCalculator`, Application sloj)

- O cijeni odlučuje **lijek**, a ne terapija: lijek s liste → **participacija**, lijek van liste → **puna cijena**, i kad je propisan terapijom.
- Cijena i participacija su **po kutiji**, a iznos je u **KM**. Primjer: 2 × Glucophage (participacija 0,50) + 3 × Nebilet (puna cijena 16,00) = 49,00 KM.
- **Cijena se čuva uz izdavanje**: stavka pamti punu cijenu kutije (`UnitPrice`) i koliko pacijent plaća (`PatientPays`), a izdavanje ukupne iznose (`TotalFullPrice`, `TotalToPay`). Kasnija promjena cijene u šifarniku ne mijenja stara izdavanja.
- Iznos računa **server**. Frontend ga prikaže prije potvrde i pošalje kao `ExpectedToPay`. Ako se cijena u međuvremenu promijenila → **409** i ništa se ne izdaje, pa se pacijentu ne naplati drugi iznos od rečenog.
- Pacijenti oslobođeni participacije nisu podržani.

**Naplata u KM ili EUR** (`Payment`)

- Farmaceut u prozoru za potvrdu bira valutu: **KM** (početna) ili **EUR**. Iznos u eurima i kurs dolaze sa servera (`GET /Currencies/convert`), a dugme „Izdaj” je isključeno dok iznos ne stigne. Druge valute s kursne liste → **400**.
- Uplata je dio izdavanja: isti `POST /Dispensings` i isti `SaveChanges`. Izdavanje ima **najviše jednu uplatu**, cijeli iznos u jednoj valuti. Ako je iznos 0 KM, uplate nema i valuta se ne bira.
- Uz uplatu se čuvaju iznos u izabranoj valuti (`Amount`), isti iznos u KM (`AmountInBam`) i **primijenjeni kurs** (`ExchangeRate`: 1,95583 za EUR, 1 za KM). Kasnija promjena kursne liste ne mijenja stare uplate.
- Frontend šalje valutu (`PaymentCurrency`) i iznos koji je farmaceut vidio (`ExpectedPaymentAmount`). Ako se kurs u međuvremenu promijenio → **409** i ništa se ne izdaje. Ako EUR nema važeći kurs, naplata u EUR nije moguća (**409**), a u KM jeste.
- Vrsta plaćanja (gotovina ili kartica) i kusur se ne evidentiraju.

**Zaokruživanje**

- Zaokružuje se **jednom, na kraju, samo ukupan iznos**, na 2 decimale. Primjer: 49,00 KM / 1,95583 = 25,0533 → **25,05 EUR**.
- *Zašto ne po stavci:* greške bi se sabirale. Primjer: tri lijeka po 0,50 KM su po stavci 3 × 0,26 = 0,78 EUR, a tačno je 1,50 / 1,95583 = 0,7669 → 0,77 EUR.
- Polovina ide **naviše** (`MidpointRounding.AwayFromZero`), npr. 2,125 → 2,13. C# bez te oznake zaokružuje polovinu na paran broj (2,12), što pacijent ne očekuje.
- Računa se u tipu `decimal`, s kursom na 6 decimala, pa nema grešaka kao kod `double`.

### Storno izdavanja

- Na stranici „Izdavanje”, ispod pronađenog pacijenta, je lista **„Dosadašnja izdavanja”** (`GET /Dispensings?PatientId=`, najnovija prva, paging). Farmaceut tu klikne „Storniraj”, vidi šta se vraća i koliko novca, upiše **obavezan razlog** i potvrdi (`PUT /Dispensings/{id}/cancel`).
- Stornira se **cijelo izdavanje**, ne pojedini lijek. Može ga stornirati svaki farmaceut, bez vremenskog ograničenja.
- **Roba** se vraća u istu seriju iz koje je izdata, jer svaka stavka pamti svoju seriju. Ako je seriji u međuvremenu istekao rok, kutije se ipak vrate, ali ih FEFO više ne izdaje.
- **Kutije terapije** se vraćaju same: preostale kutije se nigdje ne čuvaju, nego se računaju iz izdavanja koja nisu stornirana.
- **Novac** (`Refund`) se vraća u valuti i po kursu **originalne uplate**. Primjer: uplaćeno 24,54 EUR, kurs se poslije promijeni → vraća se tačno 24,54 EUR. Izdavanje od 0 KM nema ni uplatu ni povrat.
- Izdavanje se ne briše: dobije status `Cancelled` i podatke ko je stornirao, kada i zašto. Oni su na izdavanju, a ne na povratu, jer povrata ne mora biti.
- Status, lager i povrat su u jednom `SaveChanges`, pa se snimi sve ili ništa.
- **Dvostruki storno** → **409**. Ako dva farmaceuta potvrde u isto vrijeme, prođe samo prvi: `Status` je concurrency token, pa se roba i novac ne mogu vratiti dvaput.

### Dnevna provjera zaliha i rokova

- Pozadinski proces (`DailyStockCheckService : BackgroundService`) provjerava lager **svaki dan u podešeno vrijeme** i **jednom pri pokretanju aplikacije**, da se provjera nadoknadi ako je server u to vrijeme bio ugašen.
- Svaki aktivan farmaceut dobije svoju obavijest:
  - **`LowStock`**: zbir neisteklih serija je manji od `Medicine.MinStockLevel` (i lijek bez ijedne serije).
  - **`BatchExpiring`**: serija koja ima kutija ističe od danas do danas + `ExpiryWarningDays` (postavke). Već istekle serije se ne javljaju, vide se na lageru.
- **Bez duplih obavijesti**, gleda se za svakog farmaceuta posebno (obavijest pamti `MedicineId` i `StockBatchId`):
  - rok jedne serije se javi samo jednom,
  - lijek ispod minimuma se ponovo javi tek kad je poslije zadnje obavijesti stigla nova serija, a lijek je opet ispod minimuma.
- Vrijeme je u `appsettings.json`, lokalno, u formatu `HH:mm`. Neispravno vrijeme zaustavi pokretanje aplikacije, a `"Enabled": false` isključuje automatsko pokretanje (ručno i dalje radi):

  ```json
  "DailyStockCheck": { "Enabled": true, "Time": "07:00" }
  ```

- Greška u jednoj provjeri ne zaustavlja sljedeće: upiše se u evidenciju i u log.
- Sama provjera je MediatR komanda (`RunDailyStockCheckCommand`). Pokreće je `DailyStockCheckRunner`, koji vodi evidenciju, a proces samo čeka termin. U integracijskim testovima se proces ne pokreće.
- Rezultat farmaceut vidi na stranici [obavijesti](#obavijesti).

### Stanje dnevne provjere

- Svako pokretanje je jedan red u tabeli `BackgroundJobRuns`: naziv procesa, šta ga je pokrenulo (start aplikacije, raspored, ručno), početak, kraj, status (u toku, uspješno, neuspješno), broj novih obavijesti i poruka greške.
- Endpointi, samo za administratora:
  - `GET /BackgroundJobs/daily-stock-check`: da li je provjera uključena, da li upravo radi, posljednje završeno i sljedeće pokretanje
  - `GET /BackgroundJobs/runs`: historija, najnovija prva, paging i filter `Status`
  - `POST /BackgroundJobs/daily-stock-check/run`: ručno pokretanje; čeka kraj i vraća rezultat. Neuspjela provjera je takođe **200**, sa statusom `Failed`.
- **Dvije provjere nikad ne rade istovremeno.** To garantuje baza: jedinstven indeks na `JobName` važi samo za redove "u toku". Ručno pokretanje tada dobije **409**, a proces preskoči taj termin.
- **Gašenje usred provjere** ostavi red "u toku", koji bi blokirao sva sljedeća pokretanja. Zato se takvi redovi pri startu aplikacije i prije svakog pokretanja označe kao neuspješni ("Prekinuto gašenjem aplikacije."). Ovo računa na jednu instancu aplikacije.
- Evidencija i provjera imaju odvojen `DbContext`, pa neuspjela provjera ne snimi nedovršene obavijesti.
- Administrator vidi kratku poruku greške, a puni detalji su samo u logu.
- Sljedeći termin se računa iz postavki i ne čuva se u bazi.

### Obavijesti

- Pacijent dobije obavijest kad doktor **prihvati** ili **odbije** njegov zahtjev i kad mu **propiše terapiju**. Pacijent bez naloga je ne dobije, a doktorova akcija svejedno prolazi.
- Farmaceut dobije obavijesti o lageru iz [dnevne provjere](#dnevna-provjera-zaliha-i-rokova): zaliha ispod minimuma i serija kojoj ističe rok (s brojem serije i datumom).
- Pacijent i farmaceut koriste istu stranicu (`NotificationsModule`), svako u svom dijelu aplikacije.
- Obavijest pacijentu se snima u istom `SaveChanges` kao i akcija: snimi se oboje ili ništa.
- U bazi su samo vrsta (`Type`) i naziv lijeka ili dijagnoza (`Subject`). Tekst sklapa frontend iz prevoda, pa i stare obavijesti prate izabrani jezik.
- Endpointi rade za svakog prijavljenog, ali uvijek **samo za njegove** obavijesti (korisnik iz tokena); tuđa se ponaša kao nepostojeća (404):
  - `GET /Notifications` (najnovija prva, paging, `UnreadOnly`) i `GET /Notifications/unread-count`
  - `PUT /Notifications/{id}/read` i `PUT /Notifications/read-all`
- **Zvonce u zaglavlju** vidi samo pacijent. Broj se osvježava pri učitavanju, poslije označavanja i svakih 60 s (bez SignalR-a), a odjava zaustavlja osvježavanje.
- **Farmaceut** isti broj vidi u bočnom meniju, uz stavku "Obavijesti".
- Klik na obavijest je označi kao pročitanu i otvori zahtjeve ili terapije (pacijent), odnosno serije tog lijeka (farmaceut).

## Dijagrami

### ER dijagram

Izvor: [`dokumenti/er-dijagram.dbml`](dokumenti/er-dijagram.dbml)

![ER dijagram baze](dokumenti/er-dijagram.png)

### Dijagram klasa

Izvor: [`dokumenti/dijagram-klasa.md`](dokumenti/dijagram-klasa.md)

![Dijagram klasa](dokumenti/dijagram-klasa.png)

## Okruženja (environments)

| | Development | Testing | Production |
|---|---|---|---|
| Namjena | svakodnevni razvoj | lokalno, ponaša se kao produkcija | server |
| Backend profil | `https` / `http` | `https-testing` | – |
| Frontend | `npm start` | `npm run start:testing` | `npm run build` |
| Baza | `Market2026` | `Market2026_Testing` | iz konfiguracije servera |
| Demo podaci | da | da | ne |
| Swagger | da | ne | ne |
| Detalji greške (stack trace) u odgovoru | da | ne | ne |
| JWT ključ | `DEV_ONLY_…` | `TESTING_ONLY_…` | tajni ključ u `Jwt__Key` |
| CORS | `http://localhost:4200` | `http://localhost:4200` | iz konfiguracije servera |
| Email | ispis u log (`[DEV EMAIL]`) | ispis u log | SMTP (`Email__Smtp__Host`…) |
| `Frontend:BaseUrl` (link u emailu) | `http://localhost:4200` | `http://localhost:4200` | `Frontend__BaseUrl` |

**Backend** – `appsettings.json` važi za sva okruženja, a `appsettings.Development.json` / `appsettings.Testing.json` ga dopunjavaju. Connection string za Development je namjerno u `appsettings.json`, da `dotnet ef` i Package Manager Console rade bez podešavanja okruženja.

Produkcija se lokalno ne pokreće: bez pravog ključa (varijabla okruženja `Jwt__Key`, najmanje 32 znaka), dozvoljenih domena (`Cors__AllowedOrigins__0`), SMTP servera (`Email__Smtp__Host`) i adrese frontenda (`Frontend__BaseUrl`) API se ne starta. Ključevi `DEV_ONLY_…` i `TESTING_ONLY_…` su javni (u repozitoriju su) i dozvoljeni su samo u svom okruženju. Automatski testovi koriste posebno okruženje `IntegrationTests` (in-memory baza).

**Frontend** – uvijek importujte `environments/environment`:

| Fajl | Kada se koristi |
|---|---|
| `src/environments/environment.development.ts` | `npm start` / `ng serve` (API `https://localhost:7100`) |
| `src/environments/environment.testing.ts` | `npm run start:testing` (optimizovan build kao produkcija, API `https://localhost:7100`) |
| `src/environments/environment.ts` | `npm run build` (produkcija; `apiUrl` postavite prije objave) |

Access token se šalje samo na `environment.apiUrl`, nikad na druge domene.

## Migracije

Iz foldera `starter/Market.Backend` (prvi put `dotnet tool restore` instalira odgovarajuću verziju `dotnet-ef` iz `dotnet-tools.json`):

```bash
dotnet tool restore
dotnet ef migrations add NazivMigracije -p Market.Infrastructure -s Market.API -o Migrations
```

Package Manager Console (Default project: `Market.Infrastructure`, startup projekat `Market.API`):

```powershell
Add-Migration NazivMigracije
```

Baza se ažurira sama pri pokretanju API-ja (ili `Update-Database`).

## Testovi

```bash
dotnet test
```

Integracijski testovi koriste in-memory bazu (okruženje `IntegrationTests`).

## Šta starter sadrži

| Dio | Rute | Ko |
|---|---|---|
| Landing (promocije, kategorije, najnoviji proizvodi), pretraga, korpa, checkout, konvertor valuta | `/`, `/search`, `/cart`, `/checkout`, `/converter` | svi (checkout traži prijavu) |
| Registracija, zaboravljena lozinka, nova lozinka | `/auth/register`, `/auth/forgot-password`, `/auth/reset-password` | svi |
| Moje narudžbe, moj profil | `/client`, `/client/orders`, `/client/orders/:id`, `/client/profile` | prijavljeni kupac |
| Kategorije, proizvodi (slika, zalihe), promocije, narudžbe (pregled, promjena statusa, uređivanje stavki), kursna lista, moj profil (`/admin/profile`), prazna stranica za postavke aplikacije (`/admin/settings`) | `/admin/...` | administrator |

### Primjeri formi

Svaki obrazac je urađen jednom, na mjestu gdje mu je prirodno (putanje su u `Market.Frontend/src/app/modules/`):

| Obrazac | Gdje |
|---|---|
| Forma na stranici (add/edit) sa `BaseFormComponent` | `admin/catalogs/products` |
| Forma u dijalogu | `admin/catalogs/product-categories/product-category-upsert` |
| Async validator (jedinstven naziv, poziv API-ja) | `admin/catalogs/products/validators` |
| Upload slike (provjera tipa i veličine, pregled, brisanje) | `admin/catalogs/products/product-image` |
| Datepicker + cross-field validator (kraj poslije početka) | `admin/catalogs/promotions/promotion-upsert` |
| Typed FormArray (master-detail) + upozorenje pri napuštanju nesnimljene forme | `admin/orders/order-edit` |
| Autocomplete sa serverskom pretragom | `admin/orders/order-edit/product-autocomplete` |
| Stepper (wizard) | `public/checkout` |
| Cross-field validator za potvrdu lozinke | `auth/register`, `auth/reset-password`, `account/my-profile` |
| Dvije nezavisne forme na jednoj stranici | `account/my-profile` |
| Filteri sačuvani u URL-u + straničenje | `public/search-products` |
| Greške s backenda po polju | `core/forms/server-errors.ts`, korišteno u svim formama |
| Prevedene poruke validacije | `shared` komponenta `fit-field-error`, `core/forms/validation-messages.ts` |

### Valute

- Bazna valuta je KM (BAM). Kursna lista ima historiju: svaki kurs važi od `validFromUtc`, pa se iznos može preračunati po kursu na bilo koji datum. EUR je fiksno 1,95583.
- Backend: `ICurrencyConverter.ConvertAsync(iznos, iz, u, naDan)` vraća preračunati iznos, primijenjeni kurs i datum kursa. Endpointi: `GET /Currencies`, `GET /Currencies/convert`, kursna lista za admina (`/Currencies/rates`).
- Frontend: izbor valute u headeru, `money` pipe za prikaz cijena, stranica `/converter`, admin stranica „Kursna lista”.
- Cijene u drugoj valuti su informativne: narudžbe u starteru se obračunavaju u KM. Plaćanje u drugoj valuti, kurs koji se pamti uz transakciju, povrat novca i promjena valute su dio vašeg rješenja.
- Automatsko preuzimanje kurseva ECB-a (Frankfurter) je isključeno. Uključuje se sa `"ExchangeRates": { "Provider": "Frankfurter" }` u `appsettings.json` ili varijablom okruženja `ExchangeRates__Provider=Frankfurter`; ECB ne objavljuje RSD, pa se taj kurs unosi ručno.

### Nalog: registracija, zaboravljena lozinka, profil

- Registracija: `/auth/register` → `POST /api/auth/register`.
- Zaboravljena lozinka: `/auth/forgot-password` šalje jednokratni link koji važi 30 minuta (`/auth/reset-password?email=…&token=…`). Odgovor je uvijek isti, da se ne otkrije postoji li nalog. U bazi se čuva samo hash tokena.
- U Development i Testing okruženju email se ne šalje nego ispisuje u konzolu backenda i u `Logs/app-*.log` (red počinje sa `[DEV EMAIL]`), pa link kopirate odatle. Za pravi pregled emailova pokrenite Mailpit ili Papercut i postavite `Email:Smtp:Host=localhost`, `Port=1025`, `EnableSsl=false`.
- Moj profil (`/client/profile`, za admina `/admin/profile`): ime, prezime, adresa i grad (`GET/PUT /api/auth/me`) i promjena lozinke (`POST /api/auth/change-password`). Promjena ili reset lozinke odjavljuje sve ostale uređaje.
- Adresa i grad iz profila se prikazuju uz narudžbu.

### Upload slika

Slike proizvoda se snimaju u `Market.API/wwwroot/uploads/products/` (folder je u `.gitignore`) i dostupne su anonimno na `https://localhost:7100/uploads/...`. Dozvoljeni su JPEG, PNG i WEBP do 2 MB; provjerava se sadržaj fajla, ne samo ekstenzija.

### Redis

Keš je podešen, ali ga nijedan handler ne koristi. Dok je `ConnectionStrings:Redis` prazan, `ICacheService` radi u memoriji i Redis server nije potreban. Za Redis upišite npr. `localhost:6379`. Primjer upotrebe je u XML komentarima `ICacheService` i `ICatalogCacheVersionService` (keširanje `GET /Catalog/home` i poništavanje keša nakon izmjene kataloga).

## Kako obrisati ono što vam ne treba

Obrišite dio na oba kraja, pa napravite novu migraciju.

| Dio | Backend | Frontend |
|---|---|---|
| Valute | `Modules/Finance`, `Entities/Finance`, `Configurations/Finance`, `CurrenciesController`, `CurrencyConverter`, `FrankfurterExchangeRateProvider`, registracije u DI, seed | `core/services/currency`, `api-services/currencies`, `public/converter`, `admin/finance`, izbor valute u headeru; `\| money` zamijenite sa `\| currency` |
| Promocije | `Modules/Catalog/Promotions`, `PromotionEntity`, konfiguracija, `PromotionsController`, seed | `admin/catalogs/promotions`, `api-services/promotions`, `promotions-carousel` |
| Korpa i checkout | – (koristi `POST /Orders`) | `core/services/cart`, `public/cart-page`, `public/checkout`, `cart-items`, ikona korpe u headeru |
| Redis | `Abstractions/Caching`, `Infrastructure/Caching`, paket `Microsoft.Extensions.Caching.StackExchangeRedis` | – |

Uz svaki obrisani entitet uklonite i njegov `DbSet` u `IAppDbContext`/`DatabaseContext`, rute, stavke menija i prevode (`bs.json` i `en.json`).

## Izmjene u odnosu na template 2025/26

- **Sigurnost:** guard sada stvarno štiti `/admin` i `/client`; backend provjerava ulogu (`PolicyNames.Admin`, 403); log više ne sadrži lozinke ni tokene; token se šalje samo na naš API; login ne otkriva postoji li nalog (401); refresh token se rotira, a ponovna upotreba starog gasi sve sesije korisnika.
- **.NET 10:** backend je prebačen sa .NET 8 na .NET 10 (EF Core 10, Swashbuckle 10); `dotnet-ef` je lokalni alat (`dotnet tool restore`).
- **Okruženja:** Development, Testing (lokalno, kao produkcija) i Production; razvojni ključ i CORS su u `appsettings.Development.json`; frontend koristi `environment.development.ts` / `environment.testing.ts`.
- **Portovi:** API je na `https://localhost:7100` (ranije 7260); baza se zove `Market2026`.
- **Baza:** jedna nova `Init` migracija; unique indeksi poštuju soft delete; tabela `Orders` (ranije `Oders`).
- **Greške:** `ErrorDto.errors` vraća greške po polju i forme ih prikazuju; create vraća `201 { id }`, akcije bez rezultata `204`.
- **Frontend:** Angular 21.2 (bez poznatih ranjivosti), produkcijski build prolazi, folder je `Market.Frontend` (ranije `rs1-frontend-2025-26`).
- **Novo:** sve iz poglavlja „Šta starter sadrži” osim osnovnih kategorija, proizvoda i narudžbi, uključujući registraciju, zaboravljenu lozinku i profil (ranije prazne stranice).
