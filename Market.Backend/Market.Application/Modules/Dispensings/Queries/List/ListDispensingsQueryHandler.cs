using Market.Domain.Entities.Dispensings;

namespace Market.Application.Modules.Dispensings.Queries.List;

public sealed class ListDispensingsQueryHandler(IAppDbContext db)
    : IRequestHandler<ListDispensingsQuery, PageResult<ListDispensingsQueryDto>>
{
    public async Task<PageResult<ListDispensingsQueryDto>> Handle(ListDispensingsQuery request, CancellationToken ct)
    {
        // IgnoreQueryFilters: izdavanje mora prikazati i lijek koji je poslije obrisan iz šifarnika
        var q = db.Dispensings
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (request.PatientId.HasValue)
            q = q.Where(x => x.PatientId == request.PatientId.Value);

        var projectedQuery = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListDispensingsQueryDto
            {
                Id = x.Id,
                CreatedAtUtc = x.CreatedAtUtc,
                PharmacistName = x.Pharmacist.Firstname + " " + x.Pharmacist.Lastname,
                Status = x.Status,
                TotalToPay = x.TotalToPay,
                Payment = x.Payment == null ? null : new ListDispensingsQueryPaymentDto
                {
                    CurrencyCode = x.Payment.Currency.Code,
                    Amount = x.Payment.Amount,
                    ExchangeRate = x.Payment.ExchangeRate
                },
                Cancellation = x.Status != DispensingStatus.Cancelled ? null : new ListDispensingsQueryCancellationDto
                {
                    CancelledAtUtc = x.CancelledAtUtc!.Value,
                    CancelledByName = x.CancelledBy!.Firstname + " " + x.CancelledBy.Lastname,
                    Reason = x.CancellationReason!
                },
                Items = x.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new ListDispensingsQueryItemDto
                    {
                        Id = i.Id,
                        MedicineName = i.Medicine.Name,
                        MedicineForm = i.Medicine.Form,
                        BatchNumber = i.StockBatch.BatchNumber,
                        Quantity = i.Quantity
                    })
                    .ToList()
            });

        return await PageResult<ListDispensingsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
