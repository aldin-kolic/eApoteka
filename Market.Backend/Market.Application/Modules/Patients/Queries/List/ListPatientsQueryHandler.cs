namespace Market.Application.Modules.Patients.Queries.List;

public sealed class ListPatientsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListPatientsQuery, PageResult<ListPatientsQueryDto>>
{
    public async Task<PageResult<ListPatientsQueryDto>> Handle(ListPatientsQuery request, CancellationToken cancellationToken)
    {
        // Doktor vidi samo svoje pacijente (DoctorId iz tokena, ne iz zahtjeva)
        var q = ctx.Patients
            .AsNoTracking()
            .Where(x => x.DoctorId == currentUser.UserId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim().ToLower();
            q = q.Where(x => x.FirstName.ToLower().Contains(s)
                            || x.LastName.ToLower().Contains(s)
                            || x.Jmbg.Contains(s)
                            || (x.City != null && x.City.ToLower().Contains(s)));
        }

        var sorted = request.SortBy?.ToLower() switch
        {
            "firstname" => request.SortDescending ? q.OrderByDescending(x => x.FirstName) : q.OrderBy(x => x.FirstName),
            "jmbg" => request.SortDescending ? q.OrderByDescending(x => x.Jmbg) : q.OrderBy(x => x.Jmbg),
            "dateofbirth" => request.SortDescending ? q.OrderByDescending(x => x.DateOfBirth) : q.OrderBy(x => x.DateOfBirth),
            "city" => request.SortDescending ? q.OrderByDescending(x => x.City) : q.OrderBy(x => x.City),
            _ => request.SortDescending ? q.OrderByDescending(x => x.LastName) : q.OrderBy(x => x.LastName)
        };

        var projectedQuery = sorted
            .ThenBy(x => x.Id)
            .Select(x => new ListPatientsQueryDto
            {
                Id = x.Id,
                Jmbg = x.Jmbg,
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth,
                Phone = x.Phone,
                Address = x.Address,
                City = x.City,
            });

        return await PageResult<ListPatientsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}
