namespace Market.Application.Modules.Patients.Queries.JmbgAvailable;

public sealed class JmbgAvailableQuery : IRequest<JmbgAvailableQueryDto>
{
    public string Jmbg { get; init; } = string.Empty;

    // Kod izmjene: Id pacijenta kojeg uredjujemo (ne smije se "sudariti" sam sa sobom)
    public int? ExcludeId { get; init; }
}
