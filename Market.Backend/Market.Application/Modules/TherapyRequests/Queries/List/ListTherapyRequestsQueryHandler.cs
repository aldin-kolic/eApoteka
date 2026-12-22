namespace Market.Application.Modules.TherapyRequests.Queries.List;

public sealed class ListTherapyRequestsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListTherapyRequestsQuery, PageResult<ListTherapyRequestsQueryDto>>
{
    public async Task<PageResult<ListTherapyRequestsQueryDto>> Handle(ListTherapyRequestsQuery request, CancellationToken cancellationToken)
    {
        // Doktor vidi samo zahtjeve poslane njemu (DoctorId iz tokena, ne iz zahtjeva)
        var q = ctx.TherapyRequests
            .AsNoTracking()
            .Where(x => x.DoctorId == currentUser.UserId);

        if (request.Status.HasValue)
            q = q.Where(x => x.Status == request.Status.Value);

        var projectedQuery = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListTherapyRequestsQueryDto
            {
                Id = x.Id,
                PatientId = x.PatientId,
                PatientName = x.Patient.FirstName + " " + x.Patient.LastName,
                MedicineName = x.Medicine.Name,
                MedicineForm = x.Medicine.Form,
                Note = x.Note,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListTherapyRequestsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}
