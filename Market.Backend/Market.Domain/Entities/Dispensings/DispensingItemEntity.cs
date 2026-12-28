using Market.Domain.Common;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Therapies;

namespace Market.Domain.Entities.Dispensings;

/// <summary>
/// Kutije jednog lijeka iz JEDNE serije. Ako je lijek izdat iz dvije serije, to su dvije stavke,
/// pa se kod storna zna u koju seriju se vraća koliko kutija.
/// </summary>
public sealed class DispensingItemEntity : BaseEntity
{
    public int DispensingId { get; set; }
    public DispensingEntity Dispensing { get; set; } = null!;

    public int MedicineId { get; set; }
    public MedicineEntity Medicine { get; set; } = null!;

    public int StockBatchId { get; set; }
    public StockBatchEntity StockBatch { get; set; } = null!;

    // Stavka terapije po kojoj je izdato; null = lijek van liste, dodat mimo terapije
    public int? TherapyItemId { get; set; }
    public TherapyItemEntity? TherapyItem { get; set; }

    /// <summary>Broj kutija.</summary>
    public int Quantity { get; set; }

    /// <summary>Farmaceut je potvrdio da je vidio recept. Obavezno za lijek mimo terapije.</summary>
    public bool PrescriptionConfirmed { get; set; }
}
