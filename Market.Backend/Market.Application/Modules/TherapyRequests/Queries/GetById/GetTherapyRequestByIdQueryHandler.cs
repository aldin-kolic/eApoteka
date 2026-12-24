namespace Market.Application.Modules.TherapyRequests.Queries.GetById;

public sealed class GetTherapyRequestByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetTherapyRequestByIdQuery, GetTherapyRequestByIdQueryDto>
{
    public async Task<GetTherapyRequestByIdQueryDto> Handle(GetTherapyRequestByIdQuery request, CancellationToken cancellationToken)
    {
        // Tudji zahtjev se ponasa kao nepostojeci (404), da se ne otkrije da postoji
        var therapyRequest = await ctx.TherapyRequests
            .AsNoTracking()
            .Where(x => x.Id == request.Id && x.DoctorId == currentUser.UserId)
            .Select(x => new GetTherapyRequestByIdQueryDto
            {
                Id = x.Id,
                PatientId = x.PatientId,
                PatientName = x.Patient.FirstName + " " + x.Patient.LastName,
                PatientDateOfBirth = x.Patient.DateOfBirth,
                MedicineId = x.MedicineId,
                MedicineName = x.Medicine.Name,
                MedicineForm = x.Medicine.Form,
                MedicineUnitsPerPiece = x.Medicine.UnitsPerPiece,
                Note = x.Note,
                Status = x.Status,
                DoctorComment = x.DoctorComment,
                CreatedAtUtc = x.CreatedAtUtc,
                TherapyId = ctx.Therapies
                    .Where(t => t.TherapyRequestId == x.Id)
                    .Select(t => (int?)t.Id)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (therapyRequest == null)
            throw new MarketNotFoundException($"Zahtjev sa Id-om {request.Id} ne postoji.");

        return therapyRequest;
    }
}
