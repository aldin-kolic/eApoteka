namespace Market.Application.Modules.Medicines.Queries.Lookup;

/// <summary>Lijekovi za izbor u formi (autocomplete), bez cijena i zaliha.</summary>
public sealed class LookupMedicinesQuery : BasePagedQuery<LookupMedicinesQueryDto>
{
    public string? Search { get; init; }

    /// <summary>Samo jedan lijek, kad je forma otvorena s vec odabranim lijekom.</summary>
    public int? MedicineId { get; init; }
}
