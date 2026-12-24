namespace Market.Application.Modules.Medicines.Queries.Lookup;

public sealed class LookupMedicinesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<LookupMedicinesQuery, PageResult<LookupMedicinesQueryDto>>
{
    public async Task<PageResult<LookupMedicinesQueryDto>> Handle(LookupMedicinesQuery request, CancellationToken cancellationToken)
    {
        var q = ctx.Medicines.AsNoTracking();

        if (request.MedicineId.HasValue)
            q = q.Where(x => x.Id == request.MedicineId.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim().ToLower();
            q = q.Where(x => x.Name.ToLower().Contains(s));
        }

        var projectedQuery = q
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new LookupMedicinesQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Form = x.Form,
                UnitsPerPiece = x.UnitsPerPiece
            });

        return await PageResult<LookupMedicinesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}
