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

        var sorted = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDescending ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
            "atccode" => request.SortDescending ? q.OrderByDescending(x => x.AtcCode) : q.OrderBy(x => x.AtcCode),
            "form" => request.SortDescending ? q.OrderByDescending(x => x.Form) : q.OrderBy(x => x.Form),
            "manufacturer" => request.SortDescending ? q.OrderByDescending(x => x.Manufacturer) : q.OrderBy(x => x.Manufacturer),
            "isonlist" => request.SortDescending ? q.OrderByDescending(x => x.IsOnList) : q.OrderBy(x => x.IsOnList),
            "packagesize" => request.SortDescending ? q.OrderByDescending(x => x.PackageSize) : q.OrderBy(x => x.PackageSize),
            "price" => request.SortDescending ? q.OrderByDescending(x => x.Price) : q.OrderBy(x => x.Price),
            "participationamount" => request.SortDescending ? q.OrderByDescending(x => x.ParticipationAmount) : q.OrderBy(x => x.ParticipationAmount),
            "minstocklevel" => request.SortDescending ? q.OrderByDescending(x => x.MinStockLevel) : q.OrderBy(x => x.MinStockLevel),
            _ => request.SortDescending ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name)
        };

        var projectedQuery = sorted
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