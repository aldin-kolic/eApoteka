namespace Market.Application.Modules.Dispensings.Commands.Create;

/// <summary>Farmaceut se ne šalje: uzima se iz tokena.</summary>
public sealed class CreateDispensingCommand : IRequest<int>
{
    public int PatientId { get; set; }

    /// <summary>Null ako se izdaju samo lijekovi van liste.</summary>
    public int? TherapyId { get; set; }
    public List<CreateDispensingTherapyItemDto> TherapyItems { get; set; } = [];
    public List<CreateDispensingOffListItemDto> OffListItems { get; set; } = [];

    /// <summary>
    /// Iznos u KM koji je farmaceut vidio i rekao pacijentu. Ne koristi se za obračun, samo se poredi s njim:
    /// ako se cijena u međuvremenu promijenila, izdavanje se odbija (409).
    /// </summary>
    public decimal? ExpectedToPay { get; set; }

    /// <summary>Valuta u kojoj pacijent plaća: BAM ili EUR. Kad je iznos 0 KM, uplate nema i valuta se ne koristi.</summary>
    public string PaymentCurrency { get; set; } = PaymentCurrencies.Bam;

    /// <summary>
    /// Iznos u izabranoj valuti koji je farmaceut vidio (obavezan za EUR). Ako se kurs u međuvremenu promijenio,
    /// izdavanje se odbija (409), kao kod <see cref="ExpectedToPay"/>.
    /// </summary>
    public decimal? ExpectedPaymentAmount { get; set; }
}

/// <summary>Lijek po terapiji.</summary>
public sealed class CreateDispensingTherapyItemDto
{
    public int TherapyItemId { get; set; }

    /// <summary>Broj kutija.</summary>
    public int Quantity { get; set; }
}

/// <summary>Lijek van liste, dodat mimo terapije, na recept.</summary>
public sealed class CreateDispensingOffListItemDto
{
    public int MedicineId { get; set; }

    /// <summary>Broj kutija.</summary>
    public int Quantity { get; set; }
    public bool PrescriptionConfirmed { get; set; }
}
