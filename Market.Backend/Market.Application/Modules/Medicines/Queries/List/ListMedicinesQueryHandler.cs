namespace Market.Application.Modules.Medicines.Queries.List;

public sealed class ListMedicinesQueryHandler(IAppDbContext ctx) : IRequestHandler<ListMedicinesQuery, PageResult<ListMedicinesQueryDto>>
{
    public async Task<PageResult<ListMedicinesQueryDto>> Handle(ListMedicinesQuery request, CancellationToken cancellationToken)
    {
        var q = ctx.Medicines.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim().ToLower();
            q = q.Where(x => x.Name.ToLower().Contains(s)
                            || x.AtcCode.ToLower().Contains(s)
                            || x.Form.ToLower().Contains(s)
                            || x.Manufacturer.ToLower().Contains(s));
        }

        var projectedQuery = q.OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new ListMedicinesQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                AtcCode = x.AtcCode,
                Form = x.Form,
                Manufacturer = x.Manufacturer,
                IsOnList = x.IsOnList,
                PackageSize = x.PackageSize,
                Price = x.Price,
                ParticipationAmount = x.ParticipationAmount,
                MinStockLevel = x.MinStockLevel,
            });

        return await PageResult<ListMedicinesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}