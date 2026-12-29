using Market.Domain.Entities.Medicines;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Demo lijekovi za DynamicDataSeeder (kardiovaskularni, antidijabetici, astma, antibiotici).
///
/// Izvor za lijekove "na listi": Pozitivna A lista lijekova Kantona Sarajevo
/// (Ministarstvo zdravstva KS, mz.ks.gov.ba): zaštićeno ime, ATC, proizvođač,
/// pakovanje, oblik i "cijena koju priznaje Zavod". Na A listi Zavod pokriva 100%,
/// pa je participacija pacijenta 0 KM.
/// IZUZETAK: deset lijekova ima IZMIŠLJENU participaciju veću od 0 (parametar participation),
/// samo da se na demo podacima vidi obračun cijene. Na stvarnoj listi je i za njih 0 KM.
///
/// Lijekovi koji nisu na A listi (IsOnList = false) su stvarni preparati,
/// ali im je cijena PRIBLIŽNA (nije preuzeta iz zvanične liste).
/// </summary>
public static class MedicineSeedData
{
    public static IReadOnlyList<MedicineEntity> GetAll() =>
    [
        // ---------------------------------------------------------------
        // Kardiovaskularni - beta blokatori
        // ---------------------------------------------------------------
        OnList("Concor 5 mg", "C07AB07", "film tableta", "Merck KGaA", 30, 4.20m, 30, participation: 1.00m),
        OnList("Probilol 5 mg", "C07AB07", "tableta", "Bosnalijek d.d.", 30, 4.20m, 30),
        OnList("Bisocor 5 mg", "C07AB07", "tableta", "Viennapharm GmbH", 20, 2.80m, 20),
        OnList("Aminol 50 mg", "C07AB03", "tableta", "Bosnalijek d.d.", 20, 1.65m, 20),
        OnList("Dilatrend 6,25 mg", "C07AG02", "tableta", "Bosnalijek d.d.", 28, 4.46m, 20),
        OnList("Carvetrend 3,125 mg", "C07AG02", "tableta", "Pliva Hrvatska d.o.o.", 28, 2.52m, 20),
        NotOnList("Nebilet 5 mg", "C07AB12", "tableta", "Berlin-Chemie AG (Menarini Group)", 28, 16.00m, 15),

        // Kardiovaskularni - blokatori kalcijumskih kanala
        OnList("Amlodil 5 mg", "C08CA01", "kapsula, tvrda", "Bosnalijek d.d.", 20, 2.80m, 30),
        OnList("Vazotal 5 mg", "C08CA01", "tableta", "Hemofarm d.o.o.", 20, 1.81m, 30),
        OnList("Amlopin 5 mg", "C08CA01", "tableta", "Lek d.d.", 20, 2.80m, 20, participation: 0.70m),
        OnList("Lercanil 10 mg", "C08CA13", "film tableta", "Berlin-Chemie AG (Menarini Group)", 28, 5.60m, 15),

        // Kardiovaskularni - ACE inhibitori i sartani
        OnList("Enap 5 mg", "C09AA02", "tableta", "Krka d.d.", 20, 1.80m, 30),
        OnList("Prilenap 5 mg", "C09AA02", "tableta", "Hemofarm d.o.o.", 20, 1.80m, 20),
        OnList("Lopril 5 mg", "C09AA03", "tableta", "Bosnalijek d.d.", 30, 2.70m, 20),
        OnList("Skopryl 5 mg", "C09AA03", "tableta", "Alkaloid AD Skopje", 20, 1.80m, 20),
        OnList("Hypressin 2 mg", "C09AA04", "tableta", "Bosnalijek d.d.", 30, 1.80m, 20),
        OnList("Prenessa 2 mg", "C09AA04", "tableta", "Krka d.d.", 30, 1.80m, 20),
        OnList("Tritace 1,25 mg", "C09AA05", "tableta", "Sanofi-Aventis Groupe", 28, 2.43m, 20),
        OnList("Prilinda 2,5 mg", "C09AA05", "tableta", "Hemofarm d.o.o.", 28, 3.08m, 30, participation: 0.80m),
        OnList("Enox 1,25 mg", "C09AA05", "tableta", "ZADA Pharmaceuticals d.o.o.", 30, 2.60m, 20),
        OnList("Zofecard 7,5 mg", "C09AA15", "film tableta", "Berlin-Chemie AG (Menarini Group)", 28, 6.60m, 10),
        OnList("Enap HL 10 mg/12,5 mg", "C09BA02", "tableta", "Krka d.d.", 20, 3.45m, 20),
        OnList("Lopril H 10 mg/12,5 mg", "C09BA03", "tableta", "Bosnalijek d.d.", 30, 5.40m, 20),
        OnList("Tritazide 2,5 mg/12,5 mg", "C09BA05", "tableta", "Sanofi-Aventis Groupe", 28, 5.04m, 15),
        OnList("Diovan 80 mg", "C09CA03", "film tableta", "Novartis Pharma Services AG", 28, 6.16m, 15),
        OnList("Val 80 mg", "C09CA03", "film tableta", "Farmavita d.o.o.", 28, 6.16m, 20),
        OnList("Co-Diovan 80 mg/12,5 mg", "C09DA03", "film tableta", "Novartis Pharma Services AG", 28, 8.20m, 15),
        NotOnList("Lorista 50 mg", "C09CA01", "film tableta", "Krka d.d.", 30, 9.00m, 20),

        // Kardiovaskularni - statini
        OnList("Vasilip 10 mg", "C10AA01", "film tableta", "Krka d.d.", 28, 4.48m, 20),
        OnList("Protecta 10 mg", "C10AA01", "film tableta", "Farmavita d.o.o.", 28, 4.48m, 20),
        NotOnList("Atoris 20 mg", "C10AA05", "film tableta", "Krka d.d.", 30, 12.00m, 25),
        NotOnList("Sortis 20 mg", "C10AA05", "film tableta", "Pfizer", 30, 22.00m, 10),
        NotOnList("Roswera 10 mg", "C10AA07", "film tableta", "Krka d.d.", 28, 14.00m, 20),

        // Kardiovaskularni - diuretici
        OnList("Monozid 25 mg", "C03AA03", "tableta", "Farmavita d.o.o.", 30, 2.50m, 20),
        OnList("Lodix 40 mg", "C03CA01", "tableta", "Bosnalijek d.d.", 10, 1.00m, 30),
        OnList("Edemid 40 mg", "C03CA01", "tableta", "Lek d.d.", 12, 1.20m, 20),
        OnList("Tomid 5 mg", "C03CA04", "tableta", "Farmavita d.o.o.", 30, 4.05m, 15),
        OnList("Aldactone 25 mg", "C03DA01", "obložena tableta", "Riemser Pharma GmbH", 20, 1.75m, 15),
        OnList("Spilak 25 mg", "C03DA01", "film tableta", "ZADA Pharmaceuticals d.o.o.", 30, 2.60m, 15),
        NotOnList("Tertensif SR 1,5 mg", "C03BA11", "tableta s produženim oslobađanjem", "Les Laboratoires Servier", 30, 10.00m, 15),

        // Kardiovaskularni - antitrombotici
        OnList("Plavix 75 mg", "B01AC04", "film tableta", "Sanofi-Aventis Groupe", 28, 17.64m, 10, participation: 3.50m),
        OnList("Zyllt 75 mg", "B01AC04", "film tableta", "Krka d.d.", 28, 17.64m, 15),
        OnList("Acenokumarol Replek Farm 4 mg", "B01AA07", "tableta", "Replek Farm DOOEL Skopje", 20, 3.20m, 15),

        // ---------------------------------------------------------------
        // Antidijabetici - oralni
        // ---------------------------------------------------------------
        OnList("Glucophage 500 mg", "A10BA02", "film tableta", "Merck KGaA", 30, 1.69m, 30, participation: 0.50m),
        OnList("Aglikem 500 mg", "A10BA02", "film tableta", "Hemofarm d.o.o.", 30, 1.66m, 30),
        OnList("Siofor 850 mg", "A10BA02", "film tableta", "Berlin-Chemie AG (Menarini Group)", 60, 5.14m, 25),
        OnList("Siofor 1000 mg", "A10BA02", "film tableta", "Berlin-Chemie AG (Menarini Group)", 60, 5.40m, 25),
        OnList("Diabos 5 mg", "A10BB01", "tableta", "Bosnalijek d.d.", 30, 1.75m, 15),
        OnList("Melpamid 1 mg", "A10BB12", "tableta", "Bosnalijek d.d.", 30, 2.70m, 20),
        OnList("Diamell 1 mg", "A10BB12", "tableta", "ZADA Pharmaceuticals d.o.o.", 30, 2.70m, 20),
        OnList("Januvia 100 mg", "A10BH01", "film tableta", "Merck Sharp & Dohme BV", 28, 57.96m, 10, participation: 11.60m),
        OnList("Galvus 50 mg", "A10BH02", "tableta", "Novartis Pharma Services AG", 28, 24.36m, 10),
        OnList("Eucreas 50 mg/1000 mg", "A10BD08", "film tableta", "Novartis Pharma Services AG", 30, 25.80m, 10),
        NotOnList("Diaprel MR 60 mg", "A10BB09", "tableta s modifikovanim oslobađanjem", "Les Laboratoires Servier", 30, 12.00m, 15),
        NotOnList("Jardiance 10 mg", "A10BK03", "film tableta", "Boehringer Ingelheim", 30, 95.00m, 10),
        NotOnList("Forxiga 10 mg", "A10BK01", "film tableta", "AstraZeneca", 28, 90.00m, 10),

        // Antidijabetici - inzulini i GLP-1 agonisti
        // Zadnji broj kod inzulina: jedinica u jednom penu/ulošku (3 ml x 100 = 300, Toujeo 1,5 ml x 300 = 450)
        OnList("Humulin R 100 i.j./ml", "A10AB01", "otopina za injekciju u ulošku", "Eli Lilly Export S.A.", 5, 43.26m, 10, 300),
        OnList("NovoRapid FlexPen 100 j./ml", "A10AB05", "rastvor za injekciju u penu", "Novo Nordisk A/S", 5, 62.85m, 10, 300),
        OnList("Lantus 100 j./ml", "A10AE04", "rastvor za injekciju u patroni", "Sanofi-Aventis Groupe", 5, 87.35m, 10, 300, participation: 10.00m),
        OnList("Toujeo 300 j./ml", "A10AE04", "rastvor za injekciju u penu", "Sanofi-Aventis Groupe", 3, 74.73m, 10, 450),
        OnList("Tresiba 100 i.j./ml", "A10AE06", "otopina za injekciju u brizgalici", "Novo Nordisk A/S", 5, 126.00m, 5, 300),
        OnList("Victoza 6 mg/ml", "A10BJ02", "rastvor za injekciju u penu", "Novo Nordisk A/S", 2, 173.86m, 5),

        // ---------------------------------------------------------------
        // Astma i KOPB
        // ---------------------------------------------------------------
        OnList("Ventolin inhaler 100 mcg/doza", "R03AC02", "suspenzija za inhalaciju pod pritiskom", "Wellcome Limited", 200, 4.40m, 30, participation: 1.10m),
        OnList("Serevent 25 mcg/doza", "R03AC12", "suspenzija za inhalaciju pod pritiskom", "Wellcome Limited", 120, 33.23m, 10),
        OnList("Seretide inhaler 25/50 mcg", "R03AK06", "suspenzija za inhalaciju pod pritiskom", "Wellcome Limited", 120, 38.00m, 15),
        OnList("Seretide inhaler 25/125 mcg", "R03AK06", "suspenzija za inhalaciju pod pritiskom", "Wellcome Limited", 120, 49.35m, 10, participation: 9.90m),
        OnList("Respiro 25/50 mcg", "R03AK06", "suspenzija za inhalaciju pod pritiskom", "Deva Holding A.S.", 120, 38.00m, 10),
        OnList("DuoResp Spiromax 160/4,5 mcg", "R03AK07", "prašak inhalata", "Pliva Hrvatska d.o.o.", 120, 60.00m, 10),
        OnList("Foster 100/6 mcg", "R03AK08", "otopina stlačenog inhalata", "Chiesi Pharmaceuticals GmbH", 180, 84.00m, 5),
        OnList("Relvar Ellipta 92/22 mcg", "R03AK10", "prašak za inhalaciju", "Wellcome Limited", 30, 66.60m, 5),
        OnList("Qvar Autohaler 100 mcg", "R03BA01", "rastvor za inhaliranje pod pritiskom", "Pliva Hrvatska d.o.o.", 200, 28.00m, 10),
        OnList("Budelin Novolizer 200 mcg", "R03BA02", "prašak za inhalaciju", "Meda Pharmaceuticals Switzerland GmbH", 200, 31.72m, 10),
        OnList("Flixotide inhaler 125 mcg", "R03BA05", "suspenzija za inhalaciju pod pritiskom", "Wellcome Limited", 60, 12.85m, 15),
        OnList("Ontril 2 mg", "R03CC02", "tableta", "Bosnalijek d.d.", 60, 2.00m, 15),
        OnList("Ontril sirup 2 mg/5 ml", "R03CC02", "sirup (200 ml)", "Bosnalijek d.d.", 1, 3.67m, 15),
        OnList("Teokap SR 200 mg", "R03DA04", "kapsula s produženim oslobađanjem", "Nobel Ilac Sanayii ve Ticaret A.S.", 30, 2.33m, 10),
        OnList("Singulair mini 4 mg", "R03DC03", "oralne granule", "Merck Sharp & Dohme BV", 28, 27.16m, 10),
        OnList("Onceair 4 mg", "R03DC03", "tableta za žvakanje", "Abdi Ibrahim Ilac Sanayi ve Ticaret A.S.", 28, 20.16m, 10),
        NotOnList("Spiriva 18 mcg", "R03BB04", "prašak za inhalaciju, tvrda kapsula", "Boehringer Ingelheim", 30, 75.00m, 5),

        // ---------------------------------------------------------------
        // Antibiotici
        // ---------------------------------------------------------------
        OnList("Amoxibos 500 mg", "J01CA04", "kapsula, tvrda", "Bosnalijek d.d.", 16, 1.90m, 30),
        OnList("Almacin 500 mg", "J01CA04", "kapsula, tvrda", "Alkaloid AD Skopje", 16, 1.90m, 20),
        OnList("Duoclav 500 mg/125 mg", "J01CR02", "film tableta", "Bosnalijek d.d.", 15, 11.40m, 25, participation: 2.85m),
        OnList("Panklav 500 mg/125 mg", "J01CR02", "film tableta", "Hemofarm d.o.o.", 15, 11.40m, 20),
        OnList("Sumamed S 500 mg", "J01FA10", "film tableta", "Pliva Hrvatska d.o.o.", 2, 5.31m, 20),
        OnList("Azomex 500 mg", "J01FA10", "film tableta", "Bosnalijek d.d.", 3, 5.46m, 20),
        OnList("Fromilid 250 mg", "J01FA09", "film tableta", "Krka d.d.", 14, 6.30m, 15),
        OnList("Klacid SR 500 mg", "J01FA09", "tableta s modifikovanim oslobađanjem", "BGP Products S.a.r.l.", 7, 6.36m, 10),
        OnList("Eritromicin Hemofarm 500 mg", "J01FA01", "film tableta", "Hemofarm d.o.o.", 20, 6.40m, 10),
        OnList("Cephabos 500 mg", "J01DB01", "kapsula, tvrda", "Bosnalijek d.d.", 16, 3.23m, 15),
        OnList("Ciprinol 250 mg", "J01MA02", "film tableta", "Krka d.d.", 10, 3.88m, 15),
        OnList("Ciflox 250 mg", "J01MA02", "film tableta", "Farmavita d.o.o.", 10, 3.88m, 15),
        OnList("Nolicin 400 mg", "J01MA06", "film tableta", "Krka d.d.", 20, 8.36m, 10),
        OnList("Esbesul 400 mg/80 mg", "J01EE01", "tableta", "Bosnalijek d.d.", 20, 2.12m, 15),
        OnList("Bactrim 400 mg/80 mg", "J01EE01", "tableta", "F. Hoffmann-La Roche Ltd.", 20, 2.12m, 10),
        OnList("Doksiciklin HF 100 mg", "J01AA02", "kapsula, tvrda", "Hemofarm d.o.o.", 5, 0.80m, 15),
        NotOnList("Zinnat 500 mg", "J01DC02", "film tableta", "GlaxoSmithKline", 10, 20.00m, 10),
        NotOnList("Tavanic 500 mg", "J01MA12", "film tableta", "Sanofi-Aventis Groupe", 7, 25.00m, 10),
    ];

    /// <summary>Lijek s A liste: Zavod pokriva 100%, pa je participacija 0 KM osim ako je za demo zadana druga.</summary>
    private static MedicineEntity OnList(
        string name, string atcCode, string form, string manufacturer,
        int packageSize, decimal price, int minStockLevel, int? unitsPerPiece = null, decimal participation = 0m) => new()
    {
        Name = name,
        AtcCode = atcCode,
        Form = form,
        Manufacturer = manufacturer,
        IsOnList = true,
        PackageSize = packageSize,
        UnitsPerPiece = unitsPerPiece,
        Price = price,
        ParticipationAmount = participation,
        MinStockLevel = minStockLevel
    };

    /// <summary>Lijek koji nije na listi: pacijent plaća punu (približnu) cijenu.</summary>
    private static MedicineEntity NotOnList(
        string name, string atcCode, string form, string manufacturer,
        int packageSize, decimal price, int minStockLevel) => new()
    {
        Name = name,
        AtcCode = atcCode,
        Form = form,
        Manufacturer = manufacturer,
        IsOnList = false,
        PackageSize = packageSize,
        Price = price,
        ParticipationAmount = null,
        MinStockLevel = minStockLevel
    };
}
