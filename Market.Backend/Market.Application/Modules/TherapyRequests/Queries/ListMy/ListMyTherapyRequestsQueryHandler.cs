namespace Market.Application.Modules.TherapyRequests.Queries.ListMy;

public sealed class ListMyTherapyRequestsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMyTherapyRequestsQuery, PageResult<ListMyTherapyRequestsQueryDto>>
{
    public async Task<PageResult<ListMyTherapyRequestsQueryDto>> Handle(ListMyTherapyRequestsQuery request, CancellationToken cancellationToken)
    {
        var q = ctx.TherapyRequests
            .AsNoTracking()
            .Where(x => x.Patient.UserId == currentUser.UserId);

        if (request.Status.HasValue)
            q = q.Where(x => x.Status == request.Status.Value);

        var projectedQuery = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListMyTherapyRequestsQueryDto
            {
                Id = x.Id,
                MedicineId = x.MedicineId,
                MedicineName = x.Medicine.Name,
                MedicineForm = x.Medicine.Form,
                Note = x.Note,
                Status = x.Status,
                DoctorComment = x.DoctorComment,
                DoctorName = x.Doctor.Firstname + " " + x.Doctor.Lastname,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListMyTherapyRequestsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}