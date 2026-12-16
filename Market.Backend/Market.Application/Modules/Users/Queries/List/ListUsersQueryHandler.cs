namespace Market.Application.Modules.Users.Queries.List;

public sealed class ListUsersQueryHandler(IAppDbContext ctx) : IRequestHandler<ListUsersQuery, PageResult<ListUsersQueryDto>>
{
    public async Task<PageResult<ListUsersQueryDto>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
    {
        var q = ctx.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim().ToLower();
            q = q.Where(x => x.Firstname.ToLower().Contains(s)
                            || x.Lastname.ToLower().Contains(s)
                            || x.Email.ToLower().Contains(s));
        }

        if (request.IsEnabled.HasValue)
            q = q.Where(x => x.IsEnabled == request.IsEnabled.Value);

        q = request.Role switch
        {
            UserRole.Admin => q.Where(x => x.IsAdmin),
            UserRole.Doctor => q.Where(x => x.IsDoctor),
            UserRole.Pharmacist => q.Where(x => x.IsPharmacist),
            UserRole.Patient => q.Where(x => x.IsPatient),
            _ => q
        };

        var sorted = request.SortBy?.ToLower() switch
        {
            "firstname" => request.SortDescending ? q.OrderByDescending(x => x.Firstname) : q.OrderBy(x => x.Firstname),
            "lastname" => request.SortDescending ? q.OrderByDescending(x => x.Lastname) : q.OrderBy(x => x.Lastname),
            "email" => request.SortDescending ? q.OrderByDescending(x => x.Email) : q.OrderBy(x => x.Email),
            "isenabled" => request.SortDescending ? q.OrderByDescending(x => x.IsEnabled) : q.OrderBy(x => x.IsEnabled),
            "createdatutc" => request.SortDescending ? q.OrderByDescending(x => x.CreatedAtUtc) : q.OrderBy(x => x.CreatedAtUtc),
            _ => request.SortDescending ? q.OrderByDescending(x => x.Lastname) : q.OrderBy(x => x.Lastname)
        };

        var projectedQuery = sorted
            .ThenBy(x => x.Id)
            .Select(x => new ListUsersQueryDto
            {
                Id = x.Id,
                Firstname = x.Firstname,
                Lastname = x.Lastname,
                Email = x.Email,
                City = x.City,
                Role = x.IsAdmin ? UserRole.Admin 
                        : x.IsDoctor ? UserRole.Doctor
                        : x.IsPharmacist ? UserRole.Pharmacist
                        : x.IsPatient ? UserRole.Patient 
                        : UserRole.Patient,
                IsEnabled = x.IsEnabled,
                CreatedAtUtc = x.CreatedAtUtc,
            });

        return await PageResult<ListUsersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}