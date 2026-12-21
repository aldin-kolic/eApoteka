namespace Market.Application.Modules.SpecialistFindings.Queries.List;

public sealed class ListFindingsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListFindingsQuery, PageResult<ListFindingsQueryDto>>
{
    public async Task<PageResult<ListFindingsQueryDto>> Handle(ListFindingsQuery request, CancellationToken cancellationToken)
    {
        // Prvo pacijent: tudji i nepostojeci -> 404 (isto kao u #7),
        // da bi se razlikovalo od svog pacijenta bez nalaza (200 + prazna lista)
        var patientExists = await ctx.Patients
            .AnyAsync(x => x.Id == request.PatientId && x.DoctorId == currentUser.UserId, cancellationToken);

        if (!patientExists)
            throw new MarketNotFoundException($"Pacijent sa Id-om {request.PatientId} ne postoji.");

        // Najnoviji nalazi prvi; Id kao drugi kljuc da paging bude stabilan za isti datum
        var projectedQuery = ctx.SpecialistFindings
            .AsNoTracking()
            .Where(x => x.PatientId == request.PatientId)
            .OrderByDescending(x => x.FindingDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListFindingsQueryDto
            {
                Id = x.Id,
                FindingDate = x.FindingDate,
                SpecialistName = x.SpecialistName,
                Specialty = x.Specialty,
                DiagnosisCode = x.DiagnosisCode,
                Diagnosis = x.Diagnosis,
                Description = x.Description,
            });

        return await PageResult<ListFindingsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}
